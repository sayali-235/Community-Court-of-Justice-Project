import { Component, OnInit } from "@angular/core";
import { BrowseCaseService } from "../../../../Services/browsecases/browse-case.service";
import { Router } from "@angular/router";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { LanguageService } from "../../../../Services/language.service";
import { CaseService } from "../../../../Services/case/case.service";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { ActivatedRoute } from "@angular/router";
import { APP_CONSTANTS } from "../../../../constants";
import { NgxPaginationModule } from "ngx-pagination";
import { AuthService } from "../../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";
@Component({
  selector: "app-userbrowsecase",
  standalone: true,
  imports: [FormsModule, CommonModule, NgxPaginationModule, TranslateModule],
  templateUrl: "./userbrowsecase.component.html",
  styleUrl: "./userbrowsecase.component.css",
})
export class UserbrowsecaseComponent implements OnInit {
  authToken: string | null = null;
  page: number = 1;
  itemsPerPage: number = 10;
  submitted = false;
  // languages: { id: number; name: string }[] = [{ id: 1, name: "English" }];
  languages: { id: number; name: string }[] = [];
  allCases: any[] = [];
  selectedCountry: string = "";
  selectedLanguageId: number | null = null;
  selectedNatureOfCase: string = "";
  selectedJudgeRapporteur: string = "";
  searchQuery: string = "";
  browseCases: any[] = [];
  countries: string[] = [];
  natureOfCases: string[] = [];
  judgeRapporteurs: string[] = [];
  browseFromDate!: string;
  browseToDate!: string;
  formError = false;
  filteredCases: any[] = [];
  language: number = 1;
  constructor(
    private browseCaseService: BrowseCaseService,
    private router: Router,
    private languageService: LanguageService,
    private caseService: CaseService,
    private route: ActivatedRoute,
    private authService: AuthService,
  ) {}

  private getUniqueValues(data: any[], property: string): string[] {
    return [...new Set(data.map(item => item[property]))];
  }

  getDocumentUrl(path: string): string {
    return `${APP_CONSTANTS.apiUrls.fileBase}/${path}`;
  }

  download(filePath: string): void {
    const fileName = filePath.split("/").pop() || "document.pdf";

    this.caseService.downloadFile(fileName).subscribe({
      next: blob => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement("a");
        link.href = url;
        link.download = fileName;
        link.click();
        window.URL.revokeObjectURL(url);
      },
      error: err => {
        console.error("Download failed:", err);
      },
    });
  }
  loadLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: data => {
        this.languages = data;
      },
      error: err => {
        console.error("Error loading languages", err);
      },
    });
  }

  convertToMSSQLDate(input: string): string | null {
    if (!input) return null;

    const parts = input.split("/");
    if (parts.length !== 3) return null;

    const day = parseInt(parts[0], 10);
    const month = parseInt(parts[1], 10) - 1; // months are 0-based in JS
    const year = parseInt(parts[2], 10);

    const date = new Date(year, month, day);
    if (isNaN(date.getTime())) return null;

    return date.toISOString(); // MSSQL-compatible datetime
  }
  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    this.loadBrowseCases();
    this.loadLanguages();
    // this.getallcases();
    const state = history.state as { filterPayload?: any };

    if (state?.filterPayload) {
      // this.applyFilterFromState(state.filterPayload);
      this.setFilterFormValues(state.filterPayload);
      this.applyFilterFromState(state.filterPayload);
    } else {
      this.getallcases(); // fallback to loading all
      this.loadBrowseCases();
    }
  }

  onPreview(): void {
    // Example logic – adjust the route as needed
    this.router.navigate(["/user/preview-case"]);
  }

  onSubmit() {
    const isFormEmpty =
      !this.selectedCountry &&
      !this.selectedLanguageId &&
      !this.selectedNatureOfCase &&
      !this.browseFromDate &&
      !this.browseToDate &&
      !this.selectedJudgeRapporteur &&
      !this.searchQuery;

    if (isFormEmpty) {
      this.formError = true;
      return;
    }

    this.formError = false;
    const payload = {
      country: this.selectedCountry,
      languageId: this.selectedLanguageId,
      natureOfCase: this.selectedNatureOfCase,
      lodgementDateFrom: this.convertToMSSQLDate(this.browseFromDate),
      lodgementDateTo: this.convertToMSSQLDate(this.browseToDate),
      judgeRapporteur: this.selectedJudgeRapporteur,
      searchKeyword: this.searchQuery,
    };
    this.browseCaseService.filterBrowseCases(payload).subscribe(filteredCases => {
      // Log the full response to understand its structure
      console.log("Sending payload to filterBrowseCases:", payload);
      this.filteredCases = filteredCases.data;
      this.submitted = true;
    });
  }
  applyFilterFromState(payload: any) {
    this.browseCaseService.filterBrowseCases(payload).subscribe(
      filteredCases => {
        this.filteredCases = filteredCases.data;
        this.submitted = true;
        console.log("Results from homepage search:", this.filteredCases);
      },
      error => {
        console.error("Failed to filter from homepage navigation", error);
      },
    );
  }
  private convertToDateString(dateStr: string): string {
    const date = new Date(dateStr);
    if (isNaN(date.getTime())) return "";

    const day = String(date.getDate()).padStart(2, "0");
    const month = String(date.getMonth() + 1).padStart(2, "0"); // months are 0-based
    const year = date.getFullYear();

    return `${day}/${month}/${year}`;
  }

  setFilterFormValues(payload: any) {
    this.selectedCountry = payload.country || "";
    this.selectedLanguageId = payload.languageId || null;
    this.selectedNatureOfCase = payload.natureOfCase || "";
    this.browseFromDate = payload.lodgementDateFrom
      ? this.convertToDateString(payload.lodgementDateFrom)
      : "";
    this.browseToDate = payload.lodgementDateTo
      ? this.convertToDateString(payload.lodgementDateTo)
      : "";
    this.selectedJudgeRapporteur = payload.judgeRapporteur || "";
    this.searchQuery = payload.searchKeyword || "";
  }

  getallcases(): void {
    this.caseService.getAllCases().subscribe({
      next: (data: any[]) => {
        const languageFiltered = data.filter(c => c.languageId === this.language);
        if (!this.submitted) {
          // Only reset filteredCases if no filter applied
          this.filteredCases = languageFiltered;
        }
        console.log("All cases loaded on init:", this.allCases);
      },
      error: err => {
        console.error("Error loading cases on init:", err);
      },
    });
  }
  loadBrowseCases(): void {
    this.browseCaseService.getBrowseCases().subscribe({
      next: data => {
        this.browseCases = data;
        this.countries = this.getUniqueValues(data, "country");
        this.natureOfCases = this.getUniqueValues(data, "natureOfCase");
        this.judgeRapporteurs = this.getUniqueValues(data, "judgeRapporteur");
      },
      error: err => {
        console.error("Error loading browse cases", err);
      },
    });
  }
}
