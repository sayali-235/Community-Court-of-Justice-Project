import { Component } from "@angular/core";
import { Router, RouterModule } from "@angular/router";
import { EventService } from "../../../../../../Services/event/event.service";
import { APP_CONSTANTS } from "../../../../../../constants";
import { AdminTableComponent } from "../../../../../common/admin-table/admin-table/admin-table.component";
import { BackButtonComponent } from "../../../../../../shared/back-button/back-button.component";
import { Permission } from "../../../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../../../Services/permissions/permission.service";
import { CommonModule } from "@angular/common";

@Component({
  selector: "app-internationcondashboard",
  standalone: true,
  imports: [AdminTableComponent, BackButtonComponent, RouterModule, CommonModule],
  templateUrl: "./internationcondashboard.component.html",
  styleUrl: "./internationcondashboard.component.css",
})
export class internationcondashboardComponent {
  routeurl = "/proceedings";
  permission: Permission = {};
  sessions: any[] = [];
  filteredSessions: any[] = [];
  languages: any[] = [];
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];
  constructor(
    private router: Router,
    private eventService: EventService,
    private permissionService: PermissionService,
  ) {}
  searchurl = `${APP_CONSTANTS.apiUrls.event}/getAllEventByEventType?EventType=international conference`;
  deleteApiUrl = `${APP_CONSTANTS.apiUrls.event}/DeleteEvent`;
  ngOnInit(): void {
    //const userId = this.authService.getUserId(); // Or from token/session
    const moduleName = "International Conference"; // Must match backend

    this.permissionService.getPermissionsByModuleAndRoleId(moduleName).subscribe(res => {
      this.permission = res;
    });

    this.fetchLanguagesAndSessions();
  }
  fetchLanguagesAndSessions(): void {
    this.eventService.getAllEventsByType("international conference").subscribe(sessionData => {
      console.log("Raw session data fetched:", sessionData);

      this.filteredSessions = sessionData;
    });
  }

  openInNewTab(): void {
    const urlTree = this.router.createUrlTree([this.routeurl], {
      queryParams: { guest: true },
    });
    const url = window.location.origin + this.router.serializeUrl(urlTree);
    window.open(url, "_blank");
  }
}
