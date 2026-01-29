import { Component, OnInit } from "@angular/core";
import { CaseService } from "../../../../Services/case/case.service";
import { LanguageService } from "../../../../Services/language.service";
import { BrowseCaseService } from "../../../../Services/browsecases/browse-case.service";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { RouterModule } from "@angular/router";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { APP_CONSTANTS } from "../../../../constants";
import { Router } from "@angular/router";
import { Permission } from "../../../../Model/Permissions/permission";
import { PermissionService } from "../../../../Services/permissions/permission.service";
@Component({
  selector: "app-viewbrowsecases",
  standalone: true,
  imports: [CommonModule, FormsModule, AdminTableComponent, RouterModule, BackButtonComponent],
  templateUrl: "./viewbrowsecases.component.html",
  styleUrl: "./viewbrowsecases.component.css",
})
export class ViewbrowsecasesComponent implements OnInit {
  routeurl = "/userbrowsecase";
  cases: any[] = [];
  filteredCases: any[] = [];
  search = { title: "", language: "" };
  languages: any[] = [];
  permission: Permission = {};
  headers = [
    { key: "country", label: "Country" },
    { key: "languageName", label: "Language" },
    // { key: "language", label: "Language" },
    { key: "judgeRapporteur", label: "JudgeRapporteur" },
    { key: "natureOfCase", label: "NatureOfCase" },
  ];
  searchurl = `${APP_CONSTANTS.apiUrls.browseCases}/getAllBrowseCases`;
  deleteApiUrl = APP_CONSTANTS.apiUrls.browseCases;

  constructor(
    private caseService: CaseService,
    private languageService: LanguageService,
    // private router: RouterModule,
    private browseCaseService: BrowseCaseService,
    private router: Router,
    private permissionService: PermissionService,
  ) {}

  ngOnInit(): void {
    this.fetchCasesAndLanguages();
    const moduleName = "Browse Cases"; // Must match backend
    this.permissionService.getPermissionsByModuleAndRoleId(moduleName).subscribe(res => {
      this.permission = res;
    });
  }

  openInNewTab(): void {
    const urlTree = this.router.createUrlTree([this.routeurl], {
      queryParams: { guest: true },
    });
    const url = window.location.origin + this.router.serializeUrl(urlTree);
    window.open(url, "_blank");
  }

  fetchCasesAndLanguages(): void {
    // Fetch all languages first
    this.languageService.getLanguages().subscribe(languageData => {
      this.languages = languageData;

      // Fetch all cases
      this.browseCaseService.getBrowseCases().subscribe(caseData => {
        // Map language name before assigning to cases
        console.log("Fetched cases:", caseData);
        this.cases = caseData.map(c => ({
          ...c,
          language: this.getLanguageName(c.languageId),
          // updatedAt: this.formatDate(c.updatedAt),
        }));

        this.filteredCases = [...this.cases];
      });
    });
  }

  formatDate(dateStr: string): string {
    const date = new Date(dateStr);
    const day = String(date.getDate()).padStart(2, "0");
    const month = String(date.getMonth() + 1).padStart(2, "0"); // months are 0-based
    const year = date.getFullYear();
    return `${day}/${month}/${year}`;
  }

  // Get language name by languageId
  getLanguageName(languageId: number): string {
    const language = this.languages.find(lang => lang.id === languageId);
    return language ? language.name : "Unknown";
  }
  // This method is not directly called now since delete is handled by AdminTableComponent
  // The onDelete method in AdminTableComponent will be triggered when delete is clicked.
  // So, we don't need the delete method here anymore.
}
