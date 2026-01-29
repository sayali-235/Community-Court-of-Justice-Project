import { Component, OnInit } from "@angular/core";
import { APP_CONSTANTS } from "../../../../constants";
import { Judge } from "../../../../Model/structureofcourt/judge";
import { JudgeService } from "../../../../Services/judge.service";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../Services/language.service";
import { CommanAlert } from "../../../../commonFunctions";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { MatTooltip } from "@angular/material/tooltip";
import { Language } from "../../../../Model/language";
import { Permission } from "../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../Services/permissions/permission.service";

@Component({
  selector: "app-judgedashboard",
  standalone: true,
  imports: [CommonModule, RouterModule, BackButtonComponent, AdminTableComponent, MatTooltip],
  templateUrl: "./judgedashboard.component.html",
  styleUrl: "./judgedashboard.component.css",
})
export class JudgedashboardComponent implements OnInit {
  deleteUrl = `${APP_CONSTANTS.apiUrls.judge}/DeleteJudge`;

  headers = [
    { key: "name", label: "Name" },
    { key: "languageName", label: "Language" },
  ];
  searchurl = "";
  users: (Judge & { languageName?: string })[] = [];
  languageList: { id: number; name: string }[] = [];
  languages: Language[] = [];
  permission: Permission = {};
  routeurl = "";
  menusId: number = 0;

  judgeType: string = "";
  pageTitle: string = "Manage Judges";

  constructor(
    private judgeService: JudgeService,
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

        this.route.paramMap.subscribe(params => {
          const typeParam = params.get("type");

          if (
            typeParam &&
            (typeParam.toLowerCase() === "current" || typeParam.toLowerCase() === "former")
          ) {
            this.judgeType = typeParam.charAt(0).toUpperCase() + typeParam.slice(1).toLowerCase();
            this.routeurl = `/judge/${this.judgeType.toLowerCase()}`;
            this.pageTitle = `Manage ${this.judgeType} Judges`;
            this.searchurl = `${APP_CONSTANTS.apiUrls.judge}/GetAllJudgeByJudgeType?judgeType=${this.judgeType}`;

            this.loadJudges();

            // ✅ Set correct module name based on judge type
            let moduleName = "";
            if (this.judgeType === "Current") {
              moduleName = "Current Judges";
            } else if (this.judgeType === "Former") {
              moduleName = "Former Judges";
            }

            this.permissionService.getPermissionsByModuleAndRoleId(moduleName).subscribe({
              next: res => {
                this.permission = res;
                console.log("Loaded permission for module:", moduleName, res);
              },
              error: err => {
                console.error("Failed to load permission:", err);
              },
            });
          }
        });
      },
      error: err => {
        console.error("Failed to load languages", err);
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

  loadJudges(): void {
    this.judgeService.getJudgeByJugeType(this.judgeType).subscribe({
      next: (contents: Judge[]) => {
        this.users = contents.map(item => ({
          ...item,
        }));
        console.log("Loaded users with language names:", this.users);
      },
      error: () => {
        CommanAlert("Failed to load Judge", "error");
      },
    });
  }
  navigateToAddJudge(): void {
    this.router.navigate(["/admin/manage-judges/addjudge"], {
      queryParams: { id: this.menusId, type: this.judgeType.toLowerCase() },
    });
  }
}
