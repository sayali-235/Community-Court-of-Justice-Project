import { Component } from "@angular/core";
import { FaqService } from "../../../Services/faq/faq.service";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { Faq } from "../../../Model/faq/faq";
import { APP_CONSTANTS } from "../../../constants";
import { CommanAlert } from "../../../commonFunctions";
import { CommonModule } from "@angular/common";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { TranslateModule } from "@ngx-translate/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { Language } from "../../../Model/language";
import { LanguageService } from "../../../Services/language.service";
import { MatTooltip } from "@angular/material/tooltip";

@Component({
  selector: "app-faqdashboard",
  standalone: true,
  imports: [
    CommonModule,
    AdminTableComponent,
    TranslateModule,
    RouterModule,
    BackButtonComponent,
    MatTooltip,
  ],
  templateUrl: "./faqdashboard.component.html",
  styleUrl: "./faqdashboard.component.css",
})
export class FaqdashboardComponent {
  id: string = "";
  deleteUrl = `${APP_CONSTANTS.apiUrls.faqUrl}/DeleteFAQ`;
  searchUrl = `${APP_CONSTANTS.apiUrls.faqUrl}/FAQ`;
  routeurl = "/faqs";
  faqsData: Faq[] = []; // this is bound to the table
  menusId: number = 1; // replace with actual value
  languagesId: number = 1; // replace with actual value
  languages: Language[] = [];

  headers = [
    { key: "question", label: "Question" },
    { key: "languageName", label: "Language" },
  ];

  constructor(
    private faqservice: FaqService,
    private route: ActivatedRoute,
    private router: Router,
    private languageService: LanguageService,
  ) {}

  ngOnInit(): void {
    // this.id = this.route.snapshot.queryParamMap.get("id") || "";
    this.languagesId = parseInt(localStorage.getItem("language") || "1");
    this.id = this.route.snapshot.queryParamMap.get("id") || "";

    // 1. Load all languages first
    this.languageService.getLanguages().subscribe(langs => {
      this.languages = langs;
    });
    // if (this.id) {
    //   this.menusId = Number(this.id); // Convert string to number
    this.loadFAq(this.languagesId);
    // } else {
    //   console.warn("Menu ID not found in query parameters.");
    // }
  }

  openInNewTab(): void {
    const urlTree = this.router.createUrlTree([this.routeurl], {
      queryParams: { id: this.menusId, guest: true },
    });
    const url = window.location.origin + this.router.serializeUrl(urlTree);
    window.open(url, "_blank");
  }

  loadFAq(languageId: number): void {
    this.faqservice.getAllFAQs().subscribe({
      next: (contents: Faq[]) => {
        // 👇 Add language name to each item
        this.faqsData = contents.map(item => ({
          ...item,
          languageName: this.languages.find(l => l.id === item.languageId)?.name || "Unknown",
        }));
        console.log("Loaded users with language names:", this.faqsData);
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }
}
