import { Component } from "@angular/core";
import { LegalResourceService } from "../../../../Services/Legalresource/legal-resource.service";
import { Legalresource } from "../../../../Model/Legalresource/legalresource";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../Services/language.service";
import { CommanAlert } from "../../../../commonFunctions";
import { APP_CONSTANTS } from "../../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { MatTooltip } from "@angular/material/tooltip";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { Permission } from "../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../Services/permissions/permission.service";

@Component({
  selector: "app-courtrulesdashboard",
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    BackButtonComponent,
    MatTooltip,
    AdminTableComponent,
  ],
  templateUrl: "./courtrulesdashboard.component.html",
  styleUrl: "./courtrulesdashboard.component.css",
})
export class CourtrulesdashboardComponent {
  deleteUrl = `${APP_CONSTANTS.apiUrls.legalresource}/DeleteLegalResource`;
  searchurl = `${APP_CONSTANTS.apiUrls.legalresource}/GetContentByPageType?pageType=Court Rules`;

  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];

  users: Legalresource[] = [];
  languageList: { id: number; name: string }[] = [];
  permission: Permission = {};
  routeurl = "/legalresources/courtrule";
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
        console.log("Languages loaded:", langs);
        this.loadFullTextTreaties();
      },
      error: err => {
        console.error("Failed to load languages", err);
      },
    });
    const moduleName = "Court Rules"; // Must match backend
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
    const pageType = "Court Rules";

    this.legalresourceService.getLegalResourceContentByPageType(pageType).subscribe({
      next: (items: Legalresource[]) => {
        this.users = items.map(item => {
          const matchedLang = this.languageList.find(lang => lang.id === item.languageId);
          return {
            ...item,
            languageName: matchedLang ? matchedLang.name : "Unknown",
          };
        });
        console.log("Legal resources:", this.users);
      },
      error: () => {
        CommanAlert("Failed to load content", "error");
      },
    });
  }
}
