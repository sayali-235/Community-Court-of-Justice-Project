import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { MatCardModule } from "@angular/material/card";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { TranslateModule } from "@ngx-translate/core";
import { AdminTableComponent } from "../common/admin-table/admin-table/admin-table.component";
import { Aboutuscontent } from "../../Model/aboutuscontent";
import { AboutusService } from "../../Services/aboutus.service";
import { APP_CONSTANTS } from "../../constants";
import { BackButtonComponent } from "../../shared/back-button/back-button.component";
import { MatTooltip } from "@angular/material/tooltip";
import { LanguageService } from "../../Services/language.service";
import { Language } from "../../Model/language";
import { Permission } from "../../Model/Permissions/permission";
import { PermissionService } from "../../Services/permissions/permission.service";

@Component({
  selector: "app-aboutusdashboard",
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
  templateUrl: "./aboutusdashboard.component.html",
  styleUrls: ["./aboutusdashboard.component.css"],
})
export class AboutusdashboardComponent implements OnInit {
  id: string = "";
  deleteUrl = `${APP_CONSTANTS.apiUrls.aboutusUrl}`;
  permission: Permission = {};
  routeurl = "/mandatepage";
  addrouteurl = "/admin/manage-aboutus/add-aboutus";
  users: (Aboutuscontent & { languageName?: string })[] = [];
  languages: Language[] = [];
  menusId: number = 1;
  searchUrl = "";

  // 👇 Updated headers to include language name
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];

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
        console.log("searched menu id", this.menusId);

        this.loadAboutUsContent(this.menusId);
      } else {
        console.warn("Menu ID not found in query parameters.");
      }
    });
    const moduleName = "Mandate and Jurisdiction"; // Must match backend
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
        // 👇 Add language name to each item
        this.users = contents;
        // .map(item => ({
        //   ...item,
        //   languageName: this.languages.find(l => l.id === item.languageId)?.name || "Unknown",
        // }));
        console.log("Loaded users with language names:", this.users);
      },
      error: err => console.error("Failed to load About Us content:", err),
    });
  }
}
