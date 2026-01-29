import { Component, OnInit } from "@angular/core";
import { Publication } from "../../../Model/publication/publication";
import { MultimediaService } from "../../../Services/multimedia.service";
import { CommanAlert } from "../../../commonFunctions";
import { APP_CONSTANTS } from "../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { AuthService } from "../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-newsletter",
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: "./newsletter.component.html",
  styleUrl: "./newsletter.component.css",
})
export class NewsletterComponent implements OnInit {
  publicationdata: Publication[] = [];
  language: number = 1;
  groupedData: { [year: string]: Publication[] } = {};
  openAccordionId: string | null = null;
  authToken: string | null = null;

  constructor(
    private multimediaService: MultimediaService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    this.language = parseInt(localStorage.getItem("language") || "1");
    this.multimediaService.getPublicationByType("newsletter").subscribe({
      next: data => {
        this.publicationdata = data;
        this.groupPublicationsByYear();
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
      },
    });
  }

  groupPublicationsByYear(): void {
    this.groupedData = {};

    this.publicationdata.forEach(pub => {
      if (!pub.description) {
        const date = new Date(pub.publicationDate || "");
        const year = date.getFullYear().toString();

        if (!this.groupedData[year]) {
          this.groupedData[year] = [];
        }
        this.groupedData[year].push(pub);
      }
    });
  }

  toggleAccordion(id: string): void {
    this.openAccordionId = this.openAccordionId === id ? null : id;
  }

  isAccordionOpen(id: string): boolean {
    return this.openAccordionId === id;
  }

  objectKeys(obj: any): string[] {
    return Object.keys(obj);
  }

  getImageUrl(imagePath: string | undefined): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }
}
