import { Component, OnInit } from "@angular/core";
import { Tender } from "../../../Model/footer/Tender/tender";
import { AuthService } from "../../../Services/auth/auth.service";
import { FooterService } from "../../../Services/footer/footer.service";
import { APP_CONSTANTS } from "../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { RouterModule } from "@angular/router";

@Component({
  selector: "app-tenders",
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: "./tenders.component.html",
  styleUrl: "./tenders.component.css",
})
export class TendersComponent implements OnInit {
  authToken: string | null = null;
  languageId: number = 1;
  tendersData: Tender[] = [];
  filterTendersData: Tender[] = [];
  displayTendersData: Tender[] = [];
  filterType: string = "";

  constructor(
    private authService: AuthService,
    private footerService: FooterService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    this.authToken = this.authService.getToken();

    const stored = localStorage.getItem("language");
    this.languageId = stored ? +stored : 1;

    this.footerService.getAdminFooterList("GetAllTenders").subscribe({
      next: respose => {
        this.tendersData = respose;
        this.displayTendersData = this.tendersData;
      },
    });
  }

  getImageUrl(imagePath: string | undefined): string {
    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }

  tenderFilter(filterType: string) {
    // Get today's date in Indian Standard Time (IST)
    const nowIST = new Date().toLocaleString("en-US", { timeZone: "Asia/Kolkata" });
    const todayIST = new Date(nowIST).toISOString().split("T")[0]; // YYYY-MM-DD

    if (filterType === "current") {
      this.filterTendersData = this.tendersData.filter(tender => {
        if (tender.datePosted) {
          const tenderDateIST = new Date(
            new Date(tender.datePosted).toLocaleString("en-US", { timeZone: "Asia/Kolkata" }),
          )
            .toISOString()
            .split("T")[0];
          return tenderDateIST >= todayIST;
        }
        return tender;
      });
      console.log("Current Tenders:", this.filterTendersData);
      this.displayTendersData = this.filterTendersData;
      this.filterType = "Current Tenders";
    } else if (filterType === "past") {
      this.filterTendersData = this.tendersData.filter(tender => {
        if (tender.datePosted) {
          const tenderDateIST = new Date(
            new Date(tender.datePosted).toLocaleString("en-US", { timeZone: "Asia/Kolkata" }),
          )
            .toISOString()
            .split("T")[0];
          return tenderDateIST < todayIST;
        }
        return tender;
      });
      console.log("Past Tenders:", this.filterTendersData);
      this.displayTendersData = this.filterTendersData;
      this.filterType = "Past Tenders";
      // return pastTenders;
    } else if (filterType === "upcoming") {
      this.filterTendersData = this.tendersData.filter(tender => {
        if (tender.datePosted) {
          const tenderDateIST = new Date(
            new Date(tender.datePosted).toLocaleString("en-US", { timeZone: "Asia/Kolkata" }),
          )
            .toISOString()
            .split("T")[0];
          return tenderDateIST > todayIST;
        }
        return tender;
      });
      console.log("Upcoming Tenders:", this.filterTendersData);
      this.displayTendersData = this.filterTendersData;
      // return this.tendersData;
    }
  }
}
