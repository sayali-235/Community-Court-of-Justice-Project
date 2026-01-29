import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { HttpClient } from "@angular/common/http";
import { APP_CONSTANTS } from "../../../constants";
import { NewsService } from "../../../Services/newsandupdates/news.service";
import { AuthService } from "../../../Services/auth/auth.service";
import { RouterModule } from "@angular/router";
import { FormsModule } from "@angular/forms";
import { NgbDateStruct } from "@ng-bootstrap/ng-bootstrap";
import { NgbDatepickerModule } from "@ng-bootstrap/ng-bootstrap";
import { NgbDateParserFormatter } from "@ng-bootstrap/ng-bootstrap";
import { CustomDateParserFormatter } from "../custom-date-parser-formatter";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { TranslateModule } from "@ngx-translate/core";
import { Router } from "@angular/router";
import { NgxPaginationModule } from "ngx-pagination";
@Component({
  selector: "app-pressrelease",
  standalone: true,
  providers: [{ provide: NgbDateParserFormatter, useClass: CustomDateParserFormatter }],
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    NgbDatepickerModule,
    TranslateModule,
    NgxPaginationModule,
  ],
  templateUrl: "./pressrelease.component.html",
  styleUrl: "./pressrelease.component.css",
})
export class PressreleaseComponent implements OnInit {
  page: number = 1;
  itemsPerPage: number = 3;
  contentData: any[] = [];
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  authToken: string | null = null;
  fromDateStruct: NgbDateStruct | null = null;
  toDateStruct: NgbDateStruct | null = null;
  originalData: any[] = [];
  isFilterApplied = false;

  constructor(
    private http: HttpClient,
    private newsService: NewsService,
    private authService: AuthService,
    private router: Router,
  ) {}

  convertNgbDateToJSDate(dateStruct: NgbDateStruct | null): Date | null {
    return dateStruct ? new Date(dateStruct.year, dateStruct.month - 1, dateStruct.day) : null;
  }
  onPreview(): void {
    // Example logic – adjust the route as needed
    this.router.navigate(["/user/preview-case"]);
  }

  ngOnInit(): void {
    this.authToken = this.authService.getToken();
    this.loadPressReleases();
  }
  loadPressReleases(): void {
    const languageId = parseInt(localStorage.getItem("language") || "1");
    this.newsService.getNewsByType("press_release").subscribe({
      next: res => {
        // this.originalData = res.filter(item => !item.isDeleted);
        this.originalData = res.filter(item => !item.isDeleted && item.languageId === languageId);
        this.contentData = [...this.originalData];
        console.log("Press releases loaded successfully", this.contentData);
      },
      error: err => {
        console.error("Error loading press releases by type", err);
      },
    });
  }
  filterByDateRange(): void {
    this.isFilterApplied = true;
    const fromDate = this.convertNgbDateToJSDate(this.fromDateStruct);
    const toDate = this.convertNgbDateToJSDate(this.toDateStruct);

    if (!fromDate && !toDate) {
      this.contentData = [...this.originalData];
      this.isFilterApplied = false; // No filter applied
      return;
    }

    // Adjust fromDate to start of day, toDate to end of day
    if (fromDate) {
      fromDate.setHours(0, 0, 0, 0);
    }
    if (toDate) {
      toDate.setHours(23, 59, 59, 999);
    }

    this.contentData = this.originalData.filter(item => {
      const publishedDate = new Date(item.createdAt);
      return (!fromDate || publishedDate >= fromDate) && (!toDate || publishedDate <= toDate);
    });
  }

  stripHtmlAndTruncate(content: string, limit: number = 700): string {
    const tmpDiv = document.createElement("div");
    tmpDiv.innerHTML = content;
    const text = tmpDiv.textContent || tmpDiv.innerText || "";
    return text.length > limit ? text.slice(0, limit) + "..." : text;
  }

  getImageUrl(imagePath: string): string {
    const cleanBaseUrl = this.baseUrl.endsWith("/") ? this.baseUrl.slice(0, -1) : this.baseUrl;
    const cleanImagePath = imagePath.startsWith("/") ? imagePath.slice(1) : imagePath;
    return `${cleanBaseUrl}/${cleanImagePath}`;
  }

  getSectionLetter(index: number): string {
    return String.fromCharCode(65 + index); // A, B, C, ...
  }
}
