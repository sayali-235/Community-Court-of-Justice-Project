import { Component } from "@angular/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { NoticeregistrationserviceService } from "../../../Services/noticeregistrationservice/noticeregistrationservice.service";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../Services/language.service";
import { Noticeregistration } from "../../../Model/noticeregistration/noticeregistration";
import { Language } from "../../../Model/language";
import { APP_CONSTANTS } from "../../../constants";
import { CommonModule } from "@angular/common";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../../Model/Permissions/permission";
import { PermissionService } from "../../../Services/permissions/permission.service";

@Component({
  selector: "app-noticeofregistrationdashboard",
  standalone: true,
  imports: [BackButtonComponent, AdminTableComponent, CommonModule, RouterModule, MatTooltip],
  templateUrl: "./noticeofregistrationdashboard.component.html",
  styleUrl: "./noticeofregistrationdashboard.component.css",
})
export class NoticeofregistrationdashboardComponent {
  id: string = "";
  deleteUrl = `${APP_CONSTANTS.apiUrls.noticeRegistration}`;
  routeurl = "/noticeofregistrationpage";
  searchurl = "";
  addrouteurl = "/admin/manage-noticeregistration/add-edit-noticeregistration";
  users: (Noticeregistration & { languageName?: string })[] = [];
  languages: Language[] = [];
  menusId: number = 1;
  permission: Permission = {};

  // 👇 Updated headers to include language name
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];

  constructor(
    private noticeRegistrationService: NoticeregistrationserviceService,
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
        this.searchurl = `${APP_CONSTANTS.apiUrls.noticeRegistration}`;
        this.loadNoticeRegistrationContent();
      } else {
        console.warn("Menu ID not found in query parameters.");
      }
    });
    const moduleName = "Notice of Registration"; // Must match backend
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
  loadNoticeRegistrationContent(): void {
    this.noticeRegistrationService.getAllNoticeRegistration().subscribe({
      next: (contents: Noticeregistration[]) => {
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
