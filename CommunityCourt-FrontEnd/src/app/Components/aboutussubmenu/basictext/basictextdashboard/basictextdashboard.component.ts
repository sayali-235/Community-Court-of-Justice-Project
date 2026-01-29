import { Component } from "@angular/core";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { AboutusService } from "../../../../Services/aboutus.service";
import { Aboutuscontent } from "../../../../Model/aboutuscontent";
import { CommonModule } from "@angular/common";
import { MatCardModule } from "@angular/material/card";
import { TranslateModule } from "@ngx-translate/core";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { APP_CONSTANTS } from "../../../../constants";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { Language } from "../../../../Model/language";
import { LanguageService } from "../../../../Services/language.service";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../Services/permissions/permission.service";

@Component({
  selector: "app-basictextdashboard",
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    RouterModule,
    TranslateModule,
    AdminTableComponent,
    BackButtonComponent,
    MatTooltip,
  ],
  templateUrl: "./basictextdashboard.component.html",
  styleUrl: "./basictextdashboard.component.css",
})
export class BasictextdashboardComponent {
  id: string = "";
  permission: Permission = {};
  deleteUrl = `${APP_CONSTANTS.apiUrls.aboutusUrl}`;
  routeurl = "/basictextpage";
  addrouteurl = "/admin/manage-aboutus/add-aboutus";
  searchUrl = "";

  // 👇 Updated headers to include language name
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];

  users: (Aboutuscontent & { languageName?: string })[] = [];
  languages: Language[] = [];

  menusId: number = 1;

  constructor(
    private aboutusService: AboutusService,
    private route: ActivatedRoute,
    private router: Router,
    private languageService: LanguageService,
    private permissionService: PermissionService,
  ) {}

  ngOnInit(): void {
    this.id = this.route.snapshot.queryParamMap.get("id") || "";

    // 1. Load all languages first
    this.languageService.getLanguages().subscribe(langs => {
      this.languages = langs;

      if (this.id) {
        this.menusId = Number(this.id);
        this.searchUrl = `${APP_CONSTANTS.apiUrls.aboutusUrl}/ContentByMenuId?menuId=${this.menusId}`;

        this.loadAboutUsContent(this.menusId);
      } else {
        console.warn("Menu ID not found in query parameters.");
      }
    });
    const moduleName = "Basic Text"; // Must match backend
    this.permissionService.getPermissionsByModuleAndRoleId(moduleName).subscribe(res => {
      this.permission = res;
    });
  }

  openInNewTab(): void {
    const urlTree = this.router.createUrlTree([this.routeurl], {
      queryParams: { id: this.menusId, guest: true },
    });
    const url = window.location.origin + this.router.serializeUrl(urlTree);
    window.open(url, "_blank");
  }

  // 👇 Removed languageId from parameters to load all content
  loadAboutUsContent(menuId: number): void {
    this.aboutusService.getAboutUsContentByMenusId(menuId).subscribe({
      next: (contents: Aboutuscontent[]) => {
        this.users = contents.map(item => ({
          ...item,
          languageName: this.languages.find(l => l.id === item.languageId)?.name || "Unknown",
        }));
        console.log("Loaded users with language names:", this.users);
      },
      error: err => console.error("Failed to load About Us content:", err),
    });
  }

  // loadAboutUsContent(menuId: number): void {
  //   this.aboutusService.getAboutUsContentByMenusId(menuId).subscribe({
  //     next: (contents: Aboutuscontent[]) => {
  //       const uniqueSet = new Set<string>();

  //       const uniqueContents = contents.filter(item => {
  //         const key = `${item.title}_${item.languageId}`;
  //         if (uniqueSet.has(key)) {
  //           return false;
  //         } else {
  //           uniqueSet.add(key);
  //           return true;
  //         }
  //       });

  //       this.users = uniqueContents.map(item => ({
  //         ...item,
  //         languageName: this.languages.find(l => l.id === item.languageId)?.name || "Unknown",
  //       }));

  //       console.log("Filtered unique users by title + languageId:", this.users);
  //     },
  //     error: err => console.error("Failed to load About Us content:", err),
  //   });
  // }
}
