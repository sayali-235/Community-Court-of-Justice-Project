import { Component, OnInit } from "@angular/core";
import { AdminTableComponent } from "../../../../common/admin-table/admin-table/admin-table.component";
import { RouterModule } from "@angular/router";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { Router } from "@angular/router";
import { MatTooltip } from "@angular/material/tooltip";
import { EventService } from "../../../../../Services/event/event.service";
import { APP_CONSTANTS } from "../../../../../constants";
import { Permission } from "../../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../../Services/permissions/permission.service";
@Component({
  selector: "app-viewexternalcourtsessions",
  standalone: true,
  imports: [
    AdminTableComponent,
    RouterModule,
    FormsModule,
    CommonModule,
    BackButtonComponent,
    MatTooltip,
  ],
  templateUrl: "./viewexternalcourtsessions.component.html",
  styleUrl: "./viewexternalcourtsessions.component.css",
})
export class ViewexternalcourtsessionsComponent implements OnInit {
  routeurl = "/externalcourtsessions";
  sessions: any[] = [];
  filteredSessions: any[] = [];
  permission: Permission = {};
  languages: any[] = [];
  headers = [
    { key: "title", label: "Title" },
    { key: "yearOfHearing", label: "Year of Hearing" },
  ];
  constructor(
    private router: Router,
    private eventService: EventService,
    private permissionService: PermissionService,
  ) {}
  searchurl = `${APP_CONSTANTS.apiUrls.event}/getAllEventByEventType?EventType=external_court_session`;
  deleteApiUrl = `${APP_CONSTANTS.apiUrls.event}/DeleteEvent`;
  ngOnInit(): void {
    this.fetchLanguagesAndSessions();
    const moduleName = "External Court Sessions"; // Must match backend
    this.permissionService.getPermissionsByModuleAndRoleId(moduleName).subscribe(res => {
      this.permission = res;
    });
  }
  fetchLanguagesAndSessions(): void {
    this.eventService.getAllEventsByType("Conference").subscribe(sessionData => {
      console.log("Raw session data fetched:", sessionData);

      this.sessions = sessionData.map(s => ({
        ...s,
        yearOfHearing: s.eventDate ? new Date(s.eventDate).getFullYear() : "N/A",
      }));

      console.log("Mapped session data:", this.sessions);
      this.filteredSessions = [...this.sessions];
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
