import { Component } from "@angular/core";
import { FaqService } from "../../../Services/faq/faq.service";
import { Faq } from "../../../Model/faq/faq";
import { CommanAlert } from "../../../commonFunctions";
import { APP_CONSTANTS } from "../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { MatIcon } from "@angular/material/icon";
import { AuthService } from "../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-faqpage",
  standalone: true,
  imports: [CommonModule, FormsModule, MatIcon, TranslateModule],
  templateUrl: "./faqpage.component.html",
  styleUrl: "./faqpage.component.css",
})
export class FaqpageComponent {
  faqData: Faq[] = [];
  authToken: string | null = null;

  constructor(
    private faqservice: FaqService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    // ✅ Immediately check if token is available after refresh
    this.authToken = this.authService.getToken();

    this.faqservice.getAllFAQs().subscribe({
      next: data => {
        const selectedLanguage = parseInt(localStorage.getItem("language") || "1");

        // Filter based on language
        this.faqData = data
          .filter((item: any) => item.languageId === selectedLanguage)
          .map(item => ({
            ...item,
            expanded: false,
          }));

        console.log("Filtered faqData by language: ", this.faqData);
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  toggleAnswer(index: number): void {
    this.faqData.forEach((faq, i) => {
      faq.expanded = i === index ? !faq.expanded : false;
    });
  }
}
