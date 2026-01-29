import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { APP_CONSTANTS } from "../../../../../constants";
import { Legalresource } from "../../../../../Model/Legalresource/legalresource";
import { LegalResourceService } from "../../../../../Services/Legalresource/legal-resource.service";
import { LanguageService } from "../../../../../Services/language.service";
import { CommanAlert } from "../../../../../commonFunctions";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../../../common/admin-table/admin-table/admin-table.component";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../../Services/permissions/permission.service";

@Component({
  selector: "app-ractificationstatusdashboard",
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    BackButtonComponent,
    AdminTableComponent,
    MatTooltip,
  ],
  templateUrl: "./ractificationstatusdashboard.component.html",
  styleUrl: "./ractificationstatusdashboard.component.css",
})
export class RactificationstatusdashboardComponent {
  deleteUrl = `${APP_CONSTANTS.apiUrls.legalresource}/DeleteLegalResource`;
  searchurl = `${APP_CONSTANTS.apiUrls.legalresource}/GetContentByPageType?pageType=Ratification status`;
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];

  users: Legalresource[] = [];
  languageList: { id: number; name: string }[] = [];
  permission: Permission = {};
  routeurl = "/legalresource/internationaltreaties/ractificationstatus"; // Route to open in new tab
  menusId: number = 23;

  constructor(
    private legalresourceService: LegalResourceService,
    private route: ActivatedRoute,
    private languageService: LanguageService,
    private router: Router,
    private permissionService: PermissionService,
  ) {}

  ngOnInit(): void {
    const paramId = this.route.snapshot.queryParamMap.get("legalResourceId");
    if (paramId) {
      this.menusId = +paramId;
    }
    this.languageService.getLanguages().subscribe({
      next: langs => {
        this.languageList = langs;
        this.loadFullTextTreaties();
      },
      error: err => {
        console.error("Failed to load languages", err);
      },
    });
    const moduleName = "Ratification Status"; // Must match backend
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

  loadFullTextTreaties(): void {
    this.legalresourceService.getLegalResourceContentByPageType("Ratification status").subscribe({
      next: response => {
        const data = Array.isArray(response) ? response : [response];

        this.users = data.map(item => {
          const matchedLang = this.languageList.find(lang => lang.id === item.languageId);
          return {
            ...item,
            languageName: matchedLang ? matchedLang.name : "Unknown",
          };
        });
      },
      error: () => {
        CommanAlert("Failed to load content", "error");
      },
    });
  }
}
