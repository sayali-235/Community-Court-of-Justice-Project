import { Component, OnInit } from "@angular/core";
import { CaseService } from "../../../../Services/case/case.service";
import { Router } from "@angular/router";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { ActivatedRoute } from "@angular/router";
import { APP_CONSTANTS } from "../../../../constants";
import { NgxPaginationModule } from "ngx-pagination";
import { AuthService } from "../../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";
@Component({
  selector: "app-usersearchcase",
  standalone: true,
  imports: [FormsModule, CommonModule, NgxPaginationModule, TranslateModule],
  templateUrl: "./usersearchcase.component.html",
  styleUrl: "./usersearchcase.component.css",
})
export class UsersearchcaseComponent implements OnInit {
  authToken: string | null = null;
  page: number = 1;
  itemsPerPage: number = 10;
  submitted = false;
  errorMessage: string = "";
  searchType: string = "";
  searchValue: string = "";
  fromDate!: string;
  toDate!: string;
  filteredCases: any[] = [];
  allCases: any[] = [];
  // language: number = 1;
  language: number = parseInt(localStorage.getItem("language") || "1");

  constructor(
    private caseService: CaseService,
    private router: Router,
    private route: ActivatedRoute,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    console.log("Language selected from localStorage:", this.language);

    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.authToken = this.authService.getToken();
    this.route.queryParams.subscribe(params => {
      this.searchType = params["searchType"] || "";
      this.searchValue = params["searchValue"] || "";
      this.fromDate = params["fromDate"] || "";
      this.toDate = params["toDate"] || "";

      this.caseService.getAllCases().subscribe({
        next: (data: any[]) => {
          this.allCases = data.filter(c => c.languageId === this.language);
          console.log("All cases loaded (filtered by language):", this.allCases);
          // this.allCases = data;
          // console.log("All cases loaded on init:", this.allCases);
          this.applyFilters();
          this.submitted = true;
        },
        error: err => {
          console.error("Error loading cases on init:", err);
        },
      });
    });
  }

  applyFilters(): void {
    const trimmedSearchValue = (this.searchValue || "").trim().toLowerCase();
    const selectedSearchType = (this.searchType || "").trim().toLowerCase();

    this.filteredCases = this.allCases.filter(caseItem => {
      const suitNumber = (caseItem.suitNumber || "").toLowerCase();
      // const partiesInvolved = (caseItem.partiesInvolved || "").toLowerCase();
      const partyName = (caseItem.partyName || "").toLowerCase();

      const judicialNumber = (caseItem.judicialNumber || "").toLowerCase();

      let matchSearchValue = true;

      if (trimmedSearchValue) {
        switch (selectedSearchType) {
          case "suit number":
            const normalizedInput = trimmedSearchValue.startsWith("s")
              ? trimmedSearchValue.slice(1)
              : trimmedSearchValue;
            matchSearchValue = suitNumber.includes(normalizedInput);
            break;
          // case "party name":
          //   matchSearchValue = partiesInvolved.includes(trimmedSearchValue);
          //   break;
          case "party name":
            matchSearchValue = partyName.includes(trimmedSearchValue);
            break;

          case "judicial number":
            matchSearchValue = judicialNumber.includes(trimmedSearchValue);
            break;
          default:
            matchSearchValue = true;
        }
      }

      const filedDate = new Date(caseItem.filedDate);
      const fromDateValid = this.fromDate ? this.parseDate(this.fromDate) : null;
      const toDateValid = this.toDate ? this.parseDate(this.toDate) : null;

      const matchDateRange =
        (!fromDateValid || filedDate >= fromDateValid) &&
        (!toDateValid || filedDate <= toDateValid);

      return matchSearchValue && matchDateRange;
    });

    console.log("Filtered cases after applying filters:", this.filteredCases);
  }
  onPreview(): void {
    // Example logic – adjust the route as needed
    this.router.navigate(["/user/preview-case"]);
  }

  parseDate(input: string): Date | null {
    const parts = input.split("/");
    if (parts.length === 3) {
      const day = parseInt(parts[0], 10);
      const month = parseInt(parts[1], 10) - 1;
      const year = parseInt(parts[2], 10);
      return new Date(year, month, day);
    }
    return null;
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

  onSearchCases(): void {
    this.submitted = true;
    this.errorMessage = "";
    if (!this.searchType || !this.searchValue || (!this.fromDate && !this.toDate)) {
      this.errorMessage =
        "Please provide all search parameters (Suit Number, Party Name, or Judicial Number) and Date Range.";
      console.log("Please provide all search parameters.");
      return; // Don't proceed if essential parameters are missing
    }
    // Validate dates if both are provided
    const fromDateValid = this.fromDate ? this.parseDate(this.fromDate) : null;
    const toDateValid = this.toDate ? this.parseDate(this.toDate) : null;

    if (fromDateValid && toDateValid && fromDateValid > toDateValid) {
      this.errorMessage =
        "The 'From Date' cannot be later than the 'To Date'. Please correct the date range.";
      return; // Stop form submission if dates are invalid
    }
    this.caseService.getAllCases().subscribe({
      next: (data: any[]) => {
        console.log("Data fetched for search filter:", data); // Log the fetched data

        const trimmedSearchValue = (this.searchValue || "").trim().toLowerCase();
        const selectedSearchType = (this.searchType || "").trim().toLowerCase();

        this.filteredCases = data.filter(caseItem => {
          const caseNumber = (caseItem.caseNumber || "").toLowerCase();
          const suitNumber = (caseItem.suitNumber || "").toLowerCase(); // Use suitNumber if judicialNumber is missing
          const title = (caseItem.title || "").toLowerCase();
          // const partiesInvolved = (caseItem.partiesInvolved || "").toLowerCase(); // Add partiesInvolved field

          const partyName = (caseItem.partyName || "").toLowerCase();

          let matchSearchValue = true;

          if (trimmedSearchValue) {
            const judicialNumber = (caseItem.judicialNumber || "").toLowerCase();
            switch (selectedSearchType) {
              case "suit number":
                const normalizedInput = trimmedSearchValue.startsWith("s")
                  ? trimmedSearchValue.slice(1)
                  : trimmedSearchValue;
                matchSearchValue = suitNumber.includes(normalizedInput); // Use suitNumber
                break;
              // case "party name":
              //   matchSearchValue = partiesInvolved.includes(trimmedSearchValue); // Match against partiesInvolved
              //   break;

              case "party name":
                matchSearchValue = partyName.includes(trimmedSearchValue);
                break;

              case "judicial number":
                console.log("Judicial Number Check: includes", trimmedSearchValue);
                matchSearchValue = judicialNumber.includes(trimmedSearchValue);
                break;
              default:
                matchSearchValue = true;
            }
          }

          // Ensure correct date range filtering
          const filedDate = new Date(caseItem.filedDate);
          const fromDateValid = this.fromDate ? this.parseDate(this.fromDate) : null;
          const toDateValid = this.toDate ? this.parseDate(this.toDate) : null;

          const matchDateRange =
            (!fromDateValid || filedDate >= fromDateValid) &&
            (!toDateValid || filedDate <= toDateValid);

          return matchSearchValue && matchDateRange;
        });

        console.log("Filtered cases after applying filters:", this.filteredCases);
      },
      error: err => {
        console.error("Error fetching filtered cases:", err);
      },
    });
  }
}
