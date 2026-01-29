import { Component, OnInit } from "@angular/core";
import { LanguageService } from "../../../../Services/language.service";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { RouterModule } from "@angular/router";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { APP_CONSTANTS } from "../../../../constants";
import { Router } from "@angular/router";
import { NewsService } from "../../../../Services/newsandupdates/news.service";
import { MatTooltip } from "@angular/material/tooltip";
@Component({
  selector: "app-viewmaintenancealert",
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    AdminTableComponent,
    RouterModule,
    BackButtonComponent,
    RouterModule,
    MatTooltip,
  ],
  templateUrl: "./viewmaintenancealert.component.html",
  styleUrl: "./viewmaintenancealert.component.css",
})
export class ViewmaintenancealertComponent {
  routeurl = "/maintenancealerts";
  news: any[] = [];
  filterednews: any[] = [];
  search = { title: "", language: "" };
  languages: any[] = []; // Array to store fetched languages
  headers = [
    { key: "title", label: "Title" },
    // { key: "language", label: "Language" },
    { key: "languageName", label: "Language" },

    // { key: "filePath", label: "Files" },
    // { key: "updatedAt", label: "Last Updated" },
  ];
  searchurl = `${APP_CONSTANTS.apiUrls.newsAndUpdates}/getAllNewsAndUpdates`;
  deleteApiUrl = APP_CONSTANTS.apiUrls.newsAndUpdates;

  constructor(
    private newsService: NewsService,
    private languageService: LanguageService,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.fetchNewsAndLanguages();
  }
  openInNewTab(): void {
    const urlTree = this.router.createUrlTree([this.routeurl], {
      queryParams: { guest: true },
    });
    const url = window.location.origin + this.router.serializeUrl(urlTree);
    window.open(url, "_blank");
  }

  fetchNewsAndLanguages(): void {
    // Fetch all languages first
    this.languageService.getLanguages().subscribe(languageData => {
      this.languages = languageData;

      // Fetch all cases
      this.newsService.getNewsByType("maintenance_alert").subscribe(newsData => {
        // Map language name before assigning to cases
        console.log("Raw news data fetched:", newsData);
        this.news = newsData.map(c => ({
          ...c,
          languageName: c.languageName ?? this.getLanguageName(c.languageId),
          language: this.getLanguageName(c.languageId), // attach language name
          updatedAt: this.formatDate(c.updatedAt), // format date
        }));
        console.log("Mapped news data:", this.news);
        this.filterednews = [...this.news];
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
