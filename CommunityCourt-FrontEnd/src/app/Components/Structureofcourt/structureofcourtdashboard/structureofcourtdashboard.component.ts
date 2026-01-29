import { Component, OnInit } from "@angular/core";
import { APP_CONSTANTS } from "../../../constants";
import { Structurecontent } from "../../../Model/structureofcourt/structurecontent";
import { StructureofcourtService } from "../../../Services/structureofcourt.service";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { CommanAlert } from "../../../commonFunctions";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { LanguageService } from "../../../Services/language.service";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../../Model/Permissions/permission";
import { PermissionService } from "../../../Services/permissions/permission.service";

@Component({
  selector: "app-structureofcourtdashboard",
  standalone: true,
  imports: [BackButtonComponent, CommonModule, RouterModule, AdminTableComponent, MatTooltip],
  templateUrl: "./structureofcourtdashboard.component.html",
  styleUrl: "./structureofcourtdashboard.component.css",
})
export class StructureofcourtdashboardComponent implements OnInit {
  deleteUrl = `${APP_CONSTANTS.apiUrls.structureofcourt}/DeleteStructureContent`;
  searchurl = `${APP_CONSTANTS.apiUrls.structureofcourt}/GetAllStructureContent`;
  searchParam = `isBackendApiCall='true'`;
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
    { key: "planningMonitoringAndInformation", label: "Planning Monitoring And Information" },
    { key: "communicationAndInformation", label: "Communication And Information" },
  ];

  users: Structurecontent[] = [];
  languageList: { id: number; name: string }[] = [];
  permission: Permission = {};
  routeurl = "/structureofcourt";
  menusId: number = 3;

  constructor(
    private structureofcourtService: StructureofcourtService,
    private route: ActivatedRoute,
    private languageService: LanguageService,
    private router: Router,
    private permissionService: PermissionService,
  ) {}

  ngOnInit(): void {
    const paramId = this.route.snapshot.queryParamMap.get("id");
    if (paramId) {
      this.menusId = +paramId;
    }
    this.languageService.getLanguages().subscribe({
      next: langs => {
        this.languageList = langs;
        this.loadStructureContent();
      },
      error: err => {
        console.error("Failed to load languages", err);
      },
    });
    const moduleName = "Structure of the Court"; // Must match backend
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
  loadStructureContent(): void {
    this.structureofcourtService.getStructureContent("true").subscribe({
      next: data => {
        this.users = data.map(item => {
          const matchedLang = this.languageList.find(lang => lang.id === item.languageId);

          const hasPlanning = !!item.planningMonitoringAndInformation?.trim();
          const hasCommunication = !!item.communicationAndInformation?.trim();
          return {
            ...item,
            languageName: matchedLang ? matchedLang.name : "Unknown",
          };
        });
      },
      error: () => {
        CommanAlert("Failed to load structure content", "error");
      },
    });
  }

  loadLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: langs => {
        this.languageList = langs;
        console.log("Languages loaded:", langs);
      },
      error: err => {
        console.error("Failed to load languages", err);
      },
    });
  }
}
