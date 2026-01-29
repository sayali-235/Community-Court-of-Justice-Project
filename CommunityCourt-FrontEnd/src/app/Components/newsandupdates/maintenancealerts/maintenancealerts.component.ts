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
import { TranslateModule } from "@ngx-translate/core";
import { Router } from "@angular/router";
import { NgxPaginationModule } from "ngx-pagination";
@Component({
  selector: "app-maintenancealerts",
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
  templateUrl: "./maintenancealerts.component.html",
  styleUrl: "./maintenancealerts.component.css",
})
export class MaintenancealertsComponent implements OnInit {
  page: number = 1;
  itemsPerPage: number = 4;
  contentData: any[] = [];
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  authToken: string | null = null;
  fromDateStruct: NgbDateStruct | null = null;
  toDateStruct: NgbDateStruct | null = null;
  originalData: any[] = [];
  selectedTab: "current" | "history" | null = null;
  language: number = 1;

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
    // this.language = parseInt(localStorage.getItem("language") || "1");
    this.authToken = this.authService.getToken();
    // this.loadMaintenance();
    this.loadCurrentMaintenance();
  }
  // loadMaintenance(): void {
  //   this.newsService.getNewsByType("maintenance_alert").subscribe({
  //     next: res => {
  //       // this.contentData = res.filter(item => !item.isDeleted);
  //       this.originalData = res.filter(item => !item.isDeleted);
  //       this.contentData = [...this.originalData];
  //       console.log("Maintenance alerts loaded successfully", this.contentData);
  //     },
  //     error: err => {
  //       console.error("Error loading press releases by type", err);
  //     },
  //   });
  // }

  formatDateWithIST(dateString: string): string {
    const date = new Date(dateString);
    const options: Intl.DateTimeFormatOptions = {
      day: "2-digit",
      month: "2-digit",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
      hour12: true,
      timeZone: "Asia/Kolkata",
      timeZoneName: "short",
    };

    return new Intl.DateTimeFormat("en-GB", options).format(date);
  }

  loadCurrentMaintenance(): void {
    this.selectedTab = "current";
    this.language = parseInt(localStorage.getItem("language") || "1");

    this.http.get<any[]>(APP_CONSTANTS.apiUrls.currentmaintenance).subscribe({
      next: res => {
        // this.originalData = res; // store the data
        this.originalData = res.filter(c => c.languageId === this.language);
        this.contentData = [...this.originalData]; // update view
        console.log("Current Maintenance Alerts loaded successfully", this.contentData);
      },
      error: err => {
        console.error("Error loading current maintenance alerts", err);
      },
    });
  }

  loadHistoryMaintenance(): void {
    this.selectedTab = "history";
    this.http.get<any[]>(APP_CONSTANTS.apiUrls.historymaintenance).subscribe({
      next: res => {
        // this.originalData = res;
        this.originalData = res.filter(c => c.languageId === this.language);
        this.contentData = [...this.originalData];
        console.log("History Maintenance Alerts loaded successfully", this.contentData);
      },
      error: err => {
        console.error("Error loading history maintenance alerts", err);
      },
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
