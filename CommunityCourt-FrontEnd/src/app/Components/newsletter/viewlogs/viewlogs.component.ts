import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { MatCardModule } from "@angular/material/card";
import { RouterModule } from "@angular/router";
import { TranslateModule } from "@ngx-translate/core";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { NewsletterloggingService } from "../../../Services/newsletterlogging/newsletterlogging.service";
import { APP_CONSTANTS } from "../../../constants";
import { Newsletterlogging } from "../../../Model/newsletterlogging/newsletterlogging";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { NewsService } from "../../../Services/newsandupdates/news.service";

@Component({
  selector: "app-viewlogs",
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    RouterModule,
    TranslateModule,
    AdminTableComponent,
    BackButtonComponent,
  ],
  templateUrl: "./viewlogs.component.html",
  styleUrl: "./viewlogs.component.css",
})
export class ViewlogsComponent {
  newsletterlogging: Newsletterlogging[] = [];
  newsandupdates: any[] = [];
  mannageMessageViewLink = `/admin/view-logs-data`;

  deletelog = `${APP_CONSTANTS.apiUrls.newsletterlogs}`;
  searchurl = `${APP_CONSTANTS.apiUrls.newsletterlogs}/getAllLogs`;

  headers = [
    { key: "endUserName", label: "Name" },
    { key: "email", label: "E-Mail" },
  ];

  constructor(
    private newsletterservice: NewsletterloggingService,
    private newsandupdatesservice: NewsService,
  ) {}

  ngOnInit() {
    this.getAllLogs();
    this.getAllNews();
  }

  getAllLogs(): void {
    this.newsletterservice.getAllLogs().subscribe((logs: Newsletterlogging[]) => {
      this.newsletterlogging = logs.map(log => ({
        ...log,
        newsTitle: log.newsAndUpdate?.title || "",
        formattedDate: new Date(log.createdAt || "").toLocaleString("en-GB", {
          day: "2-digit",
          month: "2-digit",
          year: "numeric",
          hour: "2-digit",
          minute: "2-digit",
        }),
      }));
      console.log(this.newsletterlogging);
    });
  }

  getAllNews(): void {
    this.newsandupdatesservice.getAllNews().subscribe((news: any[]) => {
      this.newsandupdates = news;
      console.log(this.newsandupdates);
    });
  }
}
