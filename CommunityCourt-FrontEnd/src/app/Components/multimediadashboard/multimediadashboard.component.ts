import { Component, OnInit } from "@angular/core";
import { Multimedia } from "../../Model/multimedia";
import { MultimediaService } from "../../Services/homepage/multimedia.service";
import { CommanAlert } from "../../commonFunctions";
import { APP_CONSTANTS } from "../../constants";
import { CommonModule } from "@angular/common";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { AdminTableComponent } from "../common/admin-table/admin-table/admin-table.component";
import { BackButtonComponent } from "../../shared/back-button/back-button.component";
import { MatCardModule } from "@angular/material/card";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../Model/Permissions/permission";
import { PermissionService } from "../../Services/permissions/permission.service";

@Component({
  selector: "app-multimediadashboard",
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    AdminTableComponent,
    BackButtonComponent,
    MatCardModule,
    MatTooltip,
  ],
  templateUrl: "./multimediadashboard.component.html",
  styleUrls: ["./multimediadashboard.component.css"],
})
export class MultimediadashboardComponent implements OnInit {
  deleteUrl = `${APP_CONSTANTS.apiUrls.multimedia}/DeleteMultimedia`;
  searchUrl = `${APP_CONSTANTS.apiUrls.multimedia}/GetMultimediaUnique`;
  routeurl = "/media";
  permission: Permission = {};
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
    // { key: "fileType", label: "File Type" },
  ];

  users: Multimedia[] = [];

  // routeurl = "/view-multimedia"; // Update as per your route config
  menusId: number = 1;

  constructor(
    private multimediaService: MultimediaService,
    private route: ActivatedRoute,
    private router: Router,
    private permissionService: PermissionService,
  ) {}

  ngOnInit(): void {
    const paramId = this.route.snapshot.queryParamMap.get("id");
    if (paramId) {
      this.menusId = +paramId;
    }
    this.loadMultimedia();
    const moduleName = "Media"; // Must match backend
    this.permissionService.getPermissionsByModuleAndRoleId(moduleName).subscribe(res => {
      this.permission = res;
    });
  }

  loadMultimedia(): void {
    this.multimediaService.getMultimediaUnique().subscribe({
      next: data => {
        console.log("multidata", data);
        this.users = data;
      },
      error: () => {
        CommanAlert("Failed to load multimedia", "error");
      },
    });
  }

  openInNewTab(): void {
    const urlTree = this.router.createUrlTree([this.routeurl], {
      queryParams: { id: this.menusId, guest: true },
    });
    const url = window.location.origin + this.router.serializeUrl(urlTree);
    window.open(url, "_blank");
  }
}
