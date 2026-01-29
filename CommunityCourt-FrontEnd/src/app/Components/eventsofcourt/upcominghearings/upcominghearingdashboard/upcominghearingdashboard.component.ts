import { Component } from "@angular/core";
import { APP_CONSTANTS } from "../../../../constants";
import { Language } from "../../../../Model/language";
import { EventService } from "../../../../Services/event/event.service";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../Services/language.service";
import { Events } from "../../../../Model/event/events.model";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../Services/permissions/permission.service";

@Component({
  selector: "app-upcominghearingdashboard",
  standalone: true,
  imports: [
    BackButtonComponent,
    CommonModule,
    FormsModule,
    AdminTableComponent,
    RouterModule,
    MatTooltip,
  ],
  templateUrl: "./upcominghearingdashboard.component.html",
  styleUrl: "./upcominghearingdashboard.component.css",
})
export class UpcominghearingdashboardComponent {
  id: string = "";
  deleteUrl = `${APP_CONSTANTS.apiUrls.event}/DeleteEvent`;
  routeurl = "/upcominghearings";
  searchurl = `${APP_CONSTANTS.apiUrls.event}/GetAllEventByEventType`;
  addrouteurl = "admin/manage-events/addupcominghearings";
  users: (Events & { languageName?: string })[] = [];
  languages: Language[] = [];
  menusId: number = 1;
  permission: Permission = {};
  headers = [
    { key: "title", label: "Title" },
    { key: "event_Type", label: "Event Type" },
    { key: "languageName", label: "Language" },
  ];

  constructor(
    private eventService: EventService,
    private route: ActivatedRoute,
    private router: Router,
    private languageService: LanguageService,
    private permissionService: PermissionService,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languages = langs;
      this.loadEvents(); // Always load events regardless of query params
    });
    const moduleName = "Upcoming Hearings"; // Must match backend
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
  loadEvents(): void {
    this.eventService.getallEvents().subscribe({
      next: (contents: Events[]) => {
        this.users = contents;
        console.log("Loaded users with language names:", this.users);
      },
      error: err => console.error("Failed to load About Us content:", err),
    });
  }
}
