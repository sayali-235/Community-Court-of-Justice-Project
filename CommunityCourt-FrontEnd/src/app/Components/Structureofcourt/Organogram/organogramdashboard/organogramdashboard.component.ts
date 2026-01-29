import { Component } from "@angular/core";
import { APP_CONSTANTS } from "../../../../constants";
import { Causeorganogram } from "../../../../Model/structureofcourt/causeorganogram";
import { CauseorganogramService } from "../../../../Services/causeorganogram.service";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../Services/language.service";
import { CommanAlert } from "../../../../commonFunctions";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../Services/permissions/permission.service";

@Component({
  selector: "app-organogramdashboard",
  standalone: true,
  imports: [
    BackButtonComponent,
    FormsModule,
    CommonModule,
    RouterModule,
    AdminTableComponent,
    MatTooltip,
  ],
  templateUrl: "./organogramdashboard.component.html",
  styleUrl: "./organogramdashboard.component.css",
})
export class OrganogramdashboardComponent {
  deleteUrl = `${APP_CONSTANTS.apiUrls.organogram}/DeleteCauseOrganogram`;
  searchurl = `${APP_CONSTANTS.apiUrls.organogram}/GetContentByTypeofPage?typeofPage=Organogram`;
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];

  users: (Causeorganogram & { languageName?: string })[] = [];
  languageList: { id: number; name: string }[] = [];
  permission: Permission = {};
  routeurl = "/organogram";
  menusId: number = 15;

  constructor(
    private organogramService: CauseorganogramService,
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
        console.log("Languages loaded:", langs);
        this.loadOrganogram();
      },
      error: err => {
        console.error("Failed to load languages", err);
      },
    });
    const moduleName = "Organogram"; // Must match backend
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

  loadOrganogram(): void {
    this.organogramService.getCauseOrganogram("Organogram").subscribe({
      next: (contents: Causeorganogram[]) => {
        this.users = contents.map(item => ({
          ...item,
        }));
        console.log("Loaded users with language names:", this.users);
      },
      error: () => {
        CommanAlert("Failed to load organogram", "error");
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
