import { CommonModule, Location } from "@angular/common";
import { Component, Input, OnInit } from "@angular/core";
import { MatCardModule } from "@angular/material/card";
import { MatIconModule } from "@angular/material/icon";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { TranslateModule } from "@ngx-translate/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { APP_CONSTANTS } from "../../../constants";
import { MenuService } from "../../../Services/menu.service";
import { LanguageService } from "../../../Services/language.service";
import { Language } from "../../../Model/language";
import { Menu } from "../../../Model/menu";
import { MatTooltip } from "@angular/material/tooltip";

@Component({
  selector: "app-menudashboard",
  standalone: true,
  imports: [
    MatIconModule,
    CommonModule,
    MatCardModule,
    RouterModule,
    TranslateModule,
    AdminTableComponent,
    MatTooltip,
  ],
  templateUrl: "./menudashboard.component.html",
  styleUrls: ["./menudashboard.component.css"],
})
export class MenudashboardComponent implements OnInit {
  @Input() parentMenuId: number | null = null;
  allMenu: any[] = [];
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];
  users: any[] = [];
  languages: Language[] = [];
  deleteUrl = `${APP_CONSTANTS.apiUrls.menus}`;
  searchUrl = `${APP_CONSTANTS.apiUrls.menus}/GetAllMenuSubMenu`;
  searchParam: string = "";

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private menuService: MenuService,
    private languageService: LanguageService,
    private location: Location,
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const id = params["parentMenuId"];
      this.parentMenuId = id !== undefined && id !== null && id !== "null" ? +id : null;

      if (this.parentMenuId !== null) {
        this.searchParam = `parentMenuId=${this.parentMenuId}`;
      } else {
        this.searchParam = ""; // Don't pass the param when null
      }

      // Load languages first, then menus
      this.languageService.getLanguages().subscribe(langs => {
        this.languages = langs;
        this.loadAllMenus(this.searchParam); // ✅ Call this after languages are available
      });
    });
  }

  loadAllMenus(searchParam: string = ""): void {
    console.log({ searchParam });
    this.menuService.getAllMenusSubMenusNew(searchParam).subscribe({
      next: data => {
        this.allMenu = data;
        // data.map((menu: Menu) => {
        //   const lang = this.languages.find(l => l.id === menu.languageId);
        //   return {
        //     ...menu,
        //     languageName: lang ? lang.name : "N/A", // ✅ Attach language name
        //   };
        // });

        this.users = data;

        // this.loadMenus(); // Filter current view
      },
      error: err => {
        console.error("Error loading menus:", err);
      },
    });
  }

  // enrichMenusWithHasSubmenu(menus: any[]): any[] {
  //   return menus.map(menu => ({
  //     ...menu,
  //     hasSubmenu: this.allMenu.some(submenu => submenu.parentMenuId === menu.menuId),
  //   }));
  // }

  loadMenus(): void {
    if (this.parentMenuId === null) {
      this.users = this.allMenu.filter(m => m.parentMenuId === null);
    } else {
      this.users = this.allMenu.filter(m => m.parentMenuId === this.parentMenuId);
    }
  }

  viewChildren = (menuId: number): void => {
    const currentStack = this.route.snapshot.queryParamMap.get("stack");
    const parentId = this.parentMenuId !== null ? this.parentMenuId : "null";

    const updatedStack = currentStack ? `${currentStack},${parentId}` : parentId;
    console.log("Navigating with:", updatedStack);

    // 🌟 Check in allMenu (not just users)
    // const hasSubmenu = this.allMenu.some(menu => menu.parentMenuId === menuId);

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {
        parentMenuId: menuId,
      },
      queryParamsHandling: "merge",
    });

    this.parentMenuId = menuId;

    if (this.parentMenuId !== null) {
      this.searchParam = `parentMenuId=${this.parentMenuId}`;
    } else {
      this.searchParam = ""; // Don't pass the param when null
    }

    // Load languages first, then menus
    this.languageService.getLanguages().subscribe(langs => {
      this.languages = langs;
      this.loadAllMenus(this.searchParam); // ✅ Call this after languages are available
    });

    // if (hasSubmenu) {
    // } else {
    //   console.log("No submenu available for this menu.");
    // }
  };

  canDeleteMenu = (menu: any): boolean => {
    return menu.title.toLowerCase() !== "home";
  };

  goBack(): void {
    //   const stackParam = this.route.snapshot.queryParamMap.get("stack");
    //   const fromParam = this.route.snapshot.queryParamMap.get("from");

    //   if (stackParam) {
    //     const stack = stackParam.split(",");
    //     const previousParentId = stack.pop();
    //     const newStack = stack.join(",");

    //     this.router.navigate([], {
    //       relativeTo: this.route,
    //       queryParams: {
    //         parentMenuId: previousParentId !== "null" ? previousParentId : null,
    //         stack: newStack || null,
    //         from: fromParam, // 👈 Retain the original "from"
    //       },
    //       queryParamsHandling: "merge",
    //     });
    //   } else {
    //     if (this.parentMenuId === null && fromParam) {
    //       this.router.navigate([`/${fromParam}`]); // 👈 Back to where they came from
    //     } else {
    //       window.history.back();
    //     }
    //   }
    // }
    window.history.back();
  }
}
