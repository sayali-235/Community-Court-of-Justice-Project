import { Component } from "@angular/core";
import { MatCardModule } from "@angular/material/card";
import { MatIconModule } from "@angular/material/icon";
import { RouterModule } from "@angular/router";
import { TranslateModule } from "@ngx-translate/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { APP_CONSTANTS } from "../../../constants";

@Component({
  selector: "app-managefooterdashboard",
  standalone: true,
  imports: [
    MatIconModule,
    MatCardModule,
    TranslateModule,
    RouterModule,
    BackButtonComponent,
    AdminTableComponent,
  ],
  templateUrl: "./managefooterdashboard.component.html",
  styleUrl: "./managefooterdashboard.component.css",
})
export class ManagefooterdashboardComponent {
  deleteUrl = `${APP_CONSTANTS.apiUrls.footer}`;
  headers = [{ key: "title", label: "Footer Title" }];
  FootertableData = [
    { title: "Contact Information" },
    { title: "Opportunities" },
    { title: "Quick Links" },
    { title: "Legal" },
  ];
}
