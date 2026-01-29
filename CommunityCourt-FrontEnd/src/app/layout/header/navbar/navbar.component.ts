import { Component, OnInit } from "@angular/core";
import { TopHeaderComponent } from "../top-header/top-header.component";
import { CommonModule } from "@angular/common";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { Menu } from "../../../Model/menu";
import { MenuService } from "../../../Services/menu.service";
import { AuthService } from "../../../Services/auth/auth.service";

@Component({
  selector: "app-navbar",
  standalone: true,
  imports: [CommonModule, TopHeaderComponent, RouterModule],
  templateUrl: "./navbar.component.html",
  styleUrl: "./navbar.component.css",
})
export class NavbarComponent implements OnInit {
  authToken: string | null = null;
  menus: Menu[] = [];
  language: number = 1;

  constructor(
    private menuService: MenuService,
    private authService: AuthService,
    private route: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.authToken = this.authService.getToken();
    this.language = parseInt(localStorage.getItem("language") || "1");

    this.menuService.getAllMenusSubMenus().subscribe(flatMenus => {
      // Filter menus by language
      const filteredMenus = flatMenus.filter((menu: Menu) => menu.languageId === this.language);
      this.menus = this.buildMenuTree(filteredMenus);
    });
  }

  private buildMenuTree(flatMenus: Menu[]): Menu[] {
    const menuMap: { [id: number]: Menu } = {};
    const roots: Menu[] = [];

    // Initialize map
    flatMenus.forEach((menu: Menu) => {
      menu.children = [];
      menuMap[menu.menuId!] = menu;
    });

    // Build hierarchy
    flatMenus.forEach((menu: Menu) => {
      if (menu.parentMenuId) {
        menuMap[menu.parentMenuId]?.children?.push(menu);
      } else {
        roots.push(menu);
      }
    });

    // Sort recursively by displayOrder
    const sortMenus = (menus: Menu[]) => {
      menus.sort((a, b) => (a.displayOrder ?? 0) - (b.displayOrder ?? 0));
      menus.forEach(menu => {
        if (menu.children && menu.children.length > 0) {
          sortMenus(menu.children);
        }
      });
    };

    sortMenus(roots);

    return roots;
  }
}
