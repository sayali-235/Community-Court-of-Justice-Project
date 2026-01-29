import { Component, model, OnInit } from "@angular/core";
import { MatCard, MatCardModule } from "@angular/material/card";
import { MAT_DATE_FORMATS, MAT_DATE_LOCALE, MatNativeDateModule } from "@angular/material/core";
import { MatDatepicker, MatDatepickerModule } from "@angular/material/datepicker";
import { RouterModule } from "@angular/router";
import { Banner } from "../../Model/banner";
import { BannerService } from "../../Services/homepage/banner.service";
import { FormsModule } from "@angular/forms";
import { APP_CONSTANTS } from "../../constants";
import { AboutusService } from "../../Services/aboutus.service";
import { Aboutuscontent } from "../../Model/aboutuscontent";
import { NewsService } from "../../Services/newsandupdates/news.service";
import { CommonModule, DatePipe } from "@angular/common";
import { CaseService } from "../../Services/case/case.service";
import { Router } from "@angular/router";
import { WelcomecontentService } from "../../Services/homepage/welcomecontent.service";
import { Welcomecontent } from "../../Model/welcomecontent";
import { Multimedia } from "../../Model/multimedia";
import { MultimediaService } from "../../Services/homepage/multimedia.service";
import { MatInputModule } from "@angular/material/input";
import { MatFormFieldModule } from "@angular/material/form-field";
import { CUSTOM_DATE_FORMATS } from "../../date-format";
import { BrowseCaseService } from "../../Services/browsecases/browse-case.service";
import { LanguageService } from "../../Services/language.service";
import { Language } from "../../Model/language";
import { AuthService } from "../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";
@Component({
  selector: "app-homepage",
  standalone: true,
  imports: [
    MatCardModule,
    MatDatepickerModule,
    MatNativeDateModule,
    RouterModule,
    CommonModule,
    FormsModule,
    MatInputModule,
    MatFormFieldModule,
    TranslateModule,
  ],

  providers: [
    MatDatepicker,
    MatCard,
    DatePipe,
    { provide: MAT_DATE_LOCALE, useValue: "en-GB" },
    { provide: MAT_DATE_FORMATS, useValue: CUSTOM_DATE_FORMATS },
  ],
  templateUrl: "./homepage.component.html",
  styleUrl: "./homepage.component.css",
})
export class HomepageComponent implements OnInit {
  browseCases: any[] = [];
  countries: string[] = [];
  judgeRapporteurs: string[] = [];
  natureOfCases: string[] = [];
  languages: { id: number; name: string }[] = [{ id: 1, name: "English" }]; // Example default language
  menuId: number = 0;
  // Form fields
  selectedCountry: string = "";
  selectedLanguageId: number = 1;
  selectedNatureOfCase: string = "";
  selectedJudgeRapporteur: string = "";
  searchQuery: string = "";
  lodgementDateFrom: string = "";
  lodgementDateTo: string = "";
  formError = false;

  selected = model<Date | null>(null);
  cases: any[] = [];
  authToken: string | null = null;
  bannerImages: string[] = [];
  currentBannerIndex = 0;
  bannerImageUrl: string = ""; // this will store API-loaded banner URL
  baseUrl: string = APP_CONSTANTS.apiBaseUrl;

  mission: string = "";
  vision: string = "";
  coreValues: string[] = [];
  corevalue: string = "";
  aboutUsFilteredList: { title: string; content: string; languageId: number }[] = [];
  latestNews: any[] = [];
  latestDecisions: any[] = [];
  filteredCases: any[] = [];
  welcome: Welcomecontent | null = null;
  multimediaItems: Multimedia[] = [];

  // Add fields for filtering
  searchType: string = "";
  searchValue: string = "";
  fromDate!: string;
  toDate!: string;
  browseFromDate!: string;
  browseToDate!: string;
  errorMessage: string = "";
  showFullDescription: boolean = false;

  submitted = false;

  constructor(
    private bannerService: BannerService,
    private aboutusService: AboutusService,
    private newsService: NewsService,
    private datePipe: DatePipe,
    private caseService: CaseService,
    private router: Router,
    private welcomeContentService: WelcomecontentService,
    private multimediaService: MultimediaService,
    private browseCaseService: BrowseCaseService,
    private languageService: LanguageService,
    private authService: AuthService,
  ) {}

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
    this.submitted = true;
    const payload = {
      country: this.selectedCountry,
      languageId: this.selectedLanguageId,
      natureOfCase: this.selectedNatureOfCase,
      lodgementDateFrom: this.convertToMSSQLDate(this.browseFromDate),
      lodgementDateTo: this.convertToMSSQLDate(this.browseToDate),
      judgeRapporteur: this.selectedJudgeRapporteur,
      searchKeyword: this.searchQuery,
    };

    console.log("Navigating to browse cases with payload:", payload);

    this.router.navigate(["/userbrowsecase"], { state: { filterPayload: payload } });

    console.log("Submitting filter:", payload);
  }

  ngOnInit(): void {
    const lang = Number(localStorage.getItem("language"));
    this.selectedLanguageId = isNaN(lang) || lang === 0 ? 1 : lang;

    this.loadBrowseCases();
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.authToken = this.authService.getToken();
    this.loadBanner();
    this.loadLanguages();
    this.loadAboutUsContent();
    this.fetchLatestNews();
    this.fetchLatestDecisions();
    this.loadCases();
    // this.loadWelcomeContent();
    this.loadMultimedia();
    this.browseCaseService.getBrowseCases().subscribe(data => {
      this.browseCases = data;
      this.countries = [...new Set(data.map(item => item.country))];
      this.natureOfCases = [...new Set(data.map(item => item.natureOfCase))];
      this.judgeRapporteurs = [...new Set(data.map(item => item.judgeRapporteur))];
    });
  }

  // Fetch browse cases and populate filters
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
  private getUniqueValues(data: any[], property: string): string[] {
    return [...new Set(data.map(item => item[property]))];
  }

  loadLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: (data: any[]) => {
        this.languages = data;
      },
      error: err => console.error("Failed to load languages", err),
    });
  }
  loadBanner(): void {
    this.bannerService.getBanner().subscribe({
      next: (banners: Banner[]) => {
        if (banners.length > 0) {
          this.bannerImages = banners
            .filter(b => b.imagePath)
            .map(b => this.baseUrl + "/" + b.imagePath);

          if (this.bannerImages.length > 0) {
            this.bannerImageUrl = this.bannerImages[0];

            // Start rotating banners every 5 seconds
            setInterval(() => {
              this.currentBannerIndex = (this.currentBannerIndex + 1) % this.bannerImages.length;
              this.bannerImageUrl = this.bannerImages[this.currentBannerIndex];
            }, 3000); // 5000ms = 5 seconds
          }

          console.log("Banner entries:", this.bannerImages);
        }
      },
      error: err => {
        console.error("Failed to load banner:", err);
      },
    });
  }

  fetchLatestDecisions(): void {
    const languageId = parseInt(localStorage.getItem("language") || "1");
    this.newsService.getAllNews().subscribe(
      data => {
        // this.latestDecisions = data.filter(item => item.type === "press_release").slice(-3);
        this.latestDecisions = data
          .filter(
            item =>
              item.type === "press_release" && !item.isDeleted && item.languageId === languageId,
          )
          .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
          .slice(0, 3);

        console.log("latestDecisions after filter and slice:", this.latestDecisions);
      },
      error => {
        console.error("Error fetching latest decisions:", error);
      },
    );
  }

  fetchLatestNews(): void {
    const languageId = parseInt(localStorage.getItem("language") || "1");
    this.newsService.getAllNews().subscribe(
      data => {
        // this.latestNews = data.filter(item => item.type === "news_article").slice(-2);
        this.latestNews = data
          .filter(
            item =>
              item.type === "news_article" && !item.isDeleted && item.languageId === languageId,
          )
          .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
          .slice(0, 4);
      },
      error => {
        console.error("Error fetching latest news:", error);
      },
    );
  }

  loadCases(): void {
    this.caseService.getAllCases().subscribe({
      next: (data: any[]) => {
        console.log("All cases fetched:", data);
        this.filteredCases = data;
      },
      error: err => {
        console.error("Failed to fetch cases", err);
      },
    });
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

  onSearchCases(): void {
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
        console.log("data loaded in onsearchcasefunction", data);
        const trimmedSearchValue = (this.searchValue || "").trim().toLowerCase();
        const selectedSearchType = (this.searchType || "").trim().toLowerCase();

        this.filteredCases = data.filter(caseItem => {
          const caseNumber = (caseItem.caseNumber || "").toLowerCase();
          const suitNumber = (caseItem.suitNumber || "").toLowerCase(); // Use suitNumber if judicialNumber is missing
          const title = (caseItem.title || "").toLowerCase();
          // const partiesInvolved = (caseItem.partyName || "").toLowerCase(); // Add partiesInvolved field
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
          // const fromDateValid = this.fromDate ? new Date(this.fromDate) : null;
          // const toDateValid = this.toDate ? new Date(this.toDate) : null;
          const fromDateValid = this.fromDate ? this.parseDate(this.fromDate) : null;
          const toDateValid = this.toDate ? this.parseDate(this.toDate) : null;

          const matchDateRange =
            (!fromDateValid || filedDate >= fromDateValid) &&
            (!toDateValid || filedDate <= toDateValid);

          return matchSearchValue && matchDateRange;
        });

        console.log("Filtered cases after applying filters:", this.filteredCases);

        if (this.filteredCases.length >= 0) {
          this.router.navigate(["/usersearchcase"], {
            queryParams: {
              searchType: this.searchType,
              searchValue: this.searchValue,
              fromDate: this.fromDate,
              toDate: this.toDate,
            },
          });
        }
      },
      error: err => {
        console.error("Error fetching filtered cases:", err);
      },
    });
  }

  formatDate(date: string): string {
    return this.datePipe.transform(date, "dd MMM yyyy") || "";
  }
  loadAboutUsContent(): void {
    this.aboutusService.getAboutUsContent().subscribe({
      next: (contents: Aboutuscontent[]) => {
        console.log("All About Us content:", contents);

        const validTitles = [
          "Mission",
          "Missão",
          "Vision",
          "Visão",
          "Core Values",
          "corevalues",
          "Valeurs fondamentales",
          "Valores Fundamentais",
        ];

        const titleFilteredContents = contents.filter(
          content => !!content.title && validTitles.includes(content.title.trim()),
        );

        const filteredByLanguage = titleFilteredContents.filter(
          content => content.languageId === this.selectedLanguageId,
        );

        // Store final filtered data in array for rendering in template
        this.aboutUsFilteredList = filteredByLanguage
          .filter(content => content.languageId !== undefined)
          .map(content => ({
            title: content.title!.trim(),
            content: content.content ?? "",
            languageId: content.languageId as number,
          }));

        console.log("aboutUsFilteredList:", this.aboutUsFilteredList);

        // You can still extract mission, vision, and coreValues separately if needed
        filteredByLanguage.forEach(content => {
          const title = content.title?.trim();

          if (title === "Mission" || title === "Missão") {
            this.mission = content.content ?? "";
          } else if (title === "Vision" || title === "Visão") {
            this.vision = content.content ?? "";
          } else if (
            title === "Core Values" ||
            title === "corevalues" ||
            title === "Valeurs fondamentales" ||
            title === "Valores Fundamentais"
          ) {
            this.corevalue = title;
            this.coreValues = (content.content ?? "")
              .split(/\r?\n/)
              .filter(line => line.trim() !== "");
          }
        });
      },
      error: err => console.error("Failed to load About Us content:", err),
    });
  }
  // loadWelcomeContent(): void {
  //   this.welcomeContentService.getWelcomeContent().subscribe({
  //     next: (data: Welcomecontent[]) => {
  //       if (data.length > 0 && data[0].imagePath) {
  //         const welcomeItem = data[0];
  //         welcomeItem.imagePath = this.baseUrl + "/" + welcomeItem.imagePath;
  //         this.welcome = welcomeItem;
  //       } else {
  //         console.warn("No welcome content received or missing imagePath");
  //       }
  //     },
  //     error: err => {
  //       console.error("Failed to load welcome content:", err);
  //     },
  //   });
  // }
  loadMultimedia(): void {
    this.multimediaService.getMultimedia().subscribe({
      next: (items: Multimedia[]) => {
        console.log("Raw multimedia items from API:", items);

        if (!items || items.length === 0) {
          console.warn("No multimedia items found");
          return;
        }

        // Filter by selectedLanguageId first
        const languageFilteredItems = items.filter(
          item => item.languageId === this.selectedLanguageId,
        );

        if (languageFilteredItems.length === 0) {
          console.warn("No multimedia items found for the selected language.");
          return;
        }

        // Sort by latest added (highest ID) from the language-filtered set
        const sortedItems = [...languageFilteredItems].sort((a, b) => (b.id ?? 0) - (a.id ?? 0));

        // Find latest item that has a valid filePath
        const latestItem = sortedItems.find(item => !!item.filePath);

        if (!latestItem) {
          console.warn("No valid item with filePath found for the selected language.");
          return;
        }

        // Assign latest item to array
        this.multimediaItems = [latestItem];

        console.log(
          "Most recently added multimedia item (language-specific):",
          this.multimediaItems,
        );
      },
      error: (err: unknown) => {
        console.error(err instanceof Error ? err.message : err);
      },
    });
  }

  getImageUrl(filePath: string | undefined): string {
    const fullUrl = filePath ? `${APP_CONSTANTS.apiBaseUrl}/${filePath}` : "";

    return fullUrl;
  }
  toggleDescription() {
    this.showFullDescription = !this.showFullDescription;
  }
}
