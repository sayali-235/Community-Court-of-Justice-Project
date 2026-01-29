import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { MatCardModule } from "@angular/material/card";
import { Router, RouterModule } from "@angular/router";
import { TranslateModule } from "@ngx-translate/core";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { Emailtemplate } from "../../../Model/emailtemplate/emailtemplate";
import { EmailtemplateService } from "../../../Services/emailtemplate/emailtemplate.service";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { APP_CONSTANTS } from "../../../constants";

@Component({
  selector: "app-edittemplate",
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    RouterModule,
    TranslateModule,
    AdminTableComponent,
    BackButtonComponent,
  ],
  templateUrl: "./edittemplate.component.html",
  styleUrl: "./edittemplate.component.css",
})
export class EdittemplateComponent {
  emailtemplate: Emailtemplate[] = [];

  // detelesubscription = `${APP_CONSTANTS.apiUrls.newsLetterSubscription}`;
  searchurl = `${APP_CONSTANTS.apiUrls.emailtemplate}/getAllTemplates`;

  headers = [
    { key: "name", label: "Name" },
    { key: "subject", label: "Subject" },
  ];

  constructor(
    private emailtemplateservice: EmailtemplateService,
    private router: Router,
  ) {}

  ngOnInit() {
    this.getAllTemplates();
  }

  getAllTemplates(): void {
    this.emailtemplateservice.getAllTemplates().subscribe((templates: Emailtemplate[]) => {
      this.emailtemplate = templates;
      console.log(this.emailtemplate);
    });
  }
}
