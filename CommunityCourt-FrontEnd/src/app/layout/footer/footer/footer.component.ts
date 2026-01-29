import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { FooterService } from "../../../Services/footer/footer.service";
import { APP_CONSTANTS } from "../../../constants";
import { CommanAlert } from "../../../commonFunctions";
import { QuickLink } from "../../../Model/footer/quick-link/quick-info";
import { Legal } from "../../../Model/footer/legal/legal";

@Component({
  selector: "app-footer",
  standalone: true,
  imports: [CommonModule],
  templateUrl: "./footer.component.html",
  styleUrl: "./footer.component.css",
})
export class FooterComponent {
  contactInfoData: any[] = [];
  quickLinkData: QuickLink[] = [];
  legalData: Legal[] = [];
  language: number = 1;
  constructor(private footerservice: FooterService) {}

  ngOnInit(): void {
    this.language = parseInt(localStorage.getItem("language") || "1");

    this.footerservice.getFooterContactInfo(this.language).subscribe({
      next: data => {
        this.contactInfoData = data;
        console.log(data);
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
    this.footerservice.getFooterQuickLink(this.language).subscribe({
      next: data => {
        this.quickLinkData = data;
        console.log(data);
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
    this.footerservice.getFooterLegal(this.language).subscribe({
      next: data => {
        this.legalData = data;
        console.log(data);
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });

    console.log({ quickLinkData: this.quickLinkData });
    console.log({ legalData: this.legalData });
  }
}
