import { Component, OnInit } from "@angular/core";
import { FooterService } from "../../../Services/footer/footer.service";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { APP_CONSTANTS } from "../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { Tender } from "../../../Model/footer/Tender/tender";

@Component({
  selector: "app-tender-details",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: "./tender-details.component.html",
  styleUrl: "./tender-details.component.css",
})
export class TenderDetailsComponent implements OnInit {
  tenderId: string = "";
  tenderData?: Tender;

  constructor(
    private route: ActivatedRoute,
    private footerService: FooterService,
  ) {}

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get("id");
    if (idParam) {
      this.tenderId = idParam;
      this.loadtenderDetail();
    }
  }

  loadtenderDetail(): void {
    this.footerService.getFooterDataById("invitations-to-tenders", this.tenderId).subscribe({
      next: data => (this.tenderData = data),
      error: err => console.error("Error loading tender details", err),
    });
  }

  getImageUrl(imagePath: string | undefined): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }
}
