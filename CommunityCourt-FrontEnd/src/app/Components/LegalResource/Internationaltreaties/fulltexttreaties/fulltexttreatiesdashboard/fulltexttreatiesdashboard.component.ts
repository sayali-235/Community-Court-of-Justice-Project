import { Component, OnInit } from "@angular/core";
import { APP_CONSTANTS } from "../../../../../constants";
import { Legalresource } from "../../../../../Model/Legalresource/legalresource";
import { LegalResourceService } from "../../../../../Services/Legalresource/legal-resource.service";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../../Services/language.service";
import { CommanAlert } from "../../../../../commonFunctions";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { AdminTableComponent } from "../../../../common/admin-table/admin-table/admin-table.component";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../../Services/permissions/permission.service";

@Component({
  selector: "app-fulltexttreatiesdashboard",
  standalone: true,
  imports: [
    BackButtonComponent,
    CommonModule,
    RouterModule,
    FormsModule,
    AdminTableComponent,
    MatTooltip,
  ],
  templateUrl: "./fulltexttreatiesdashboard.component.html",
  styleUrls: ["./fulltexttreatiesdashboard.component.css"],
})
export class FulltexttreatiesdashboardComponent implements OnInit {
  deleteUrl = `${APP_CONSTANTS.apiUrls.legalresource}/DeleteLegalResource`;
  searchurl = `${APP_CONSTANTS.apiUrls.legalresource}/GetContentByPageType?pageType=Full-Text Treaties`;
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];

  users: Legalresource[] = [];
  languageList: { id: number; name: string }[] = [];
  permission: Permission = {};
  routeurl = "/legalresource/internationaltreaties/full-texttreaties"; // Route to open in new tab
  menusId: number = 24;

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
    const moduleName = "Full-Text Treaties"; // Must match backend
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
    this.legalresourceService.getLegalResourceContentByPageType("Full-Text Treaties").subscribe({
      next: response => {
        const data = Array.isArray(response) ? response : [response];

        this.users = data.map(item => {
          return {
            ...item,
          };
        });
      },
      error: () => {
        CommanAlert("Failed to load content", "error");
      },
    });
  }
}
