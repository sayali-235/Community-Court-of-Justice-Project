import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { MatCardModule } from "@angular/material/card";
import { RouterModule } from "@angular/router";
import { TranslateModule } from "@ngx-translate/core";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { Newsletter } from "../../../Model/newsletter/newsletter";
import { NewsService } from "../../../Services/newsandupdates/news.service";
import { NewsletterService } from "../../../Services/newsletter/newsletter.service";
import { APP_CONSTANTS } from "../../../constants";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";

@Component({
  selector: "app-editsubscription",
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    RouterModule,
    TranslateModule,
    AdminTableComponent,
    BackButtonComponent,
  ],
  templateUrl: "./editsubscription.component.html",
  styleUrl: "./editsubscription.component.css",
})
export class EditsubscriptionComponent {
  newsletter: Newsletter[] = [];

  detelesubscription = `${APP_CONSTANTS.apiUrls.newsLetterSubscription}`;
  searchAPI = APP_CONSTANTS.apiUrls.newsLetterSearchAPI;

  headers = [
    { key: "name", label: "Name" },
    { key: "email", label: "E-Mail" },
  ];

  constructor(private newsletterservice: NewsletterService) {}

  ngOnInit() {
    this.getAllSubscriptions();
  }

  getAllSubscriptions(): void {
    this.newsletterservice.getAllSubscriptions().subscribe((subscriptions: Newsletter[]) => {
      this.newsletter = subscriptions;
      console.log(this.newsletter);
    });
  }
}
