import { Component } from "@angular/core";
import { Publication } from "../../../Model/publication/publication";
import { MultimediaService } from "../../../Services/multimedia.service";
import { APP_CONSTANTS } from "../../../constants";
import { CommanAlert } from "../../../commonFunctions";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { AuthService } from "../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-bulletin",
  standalone: true,
  imports: [FormsModule, CommonModule, TranslateModule],
  templateUrl: "./bulletin.component.html",
  styleUrl: "./bulletin.component.css",
})
export class BulletinComponent {
  publicationdata: Publication[] = [];
  filteredPublicationData: Publication[] = [];
  language: number = 1;
  authToken: string | null = null;
  searchText: string = "";

  constructor(
    private multimediaService: MultimediaService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.language = parseInt(localStorage.getItem("language") || "1");

    this.multimediaService.getPublicationByType("bulletin").subscribe({
      next: data => {
        this.publicationdata = data;
        this.filteredPublicationData = this.getPDFs(data);
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  getImageUrl(imagePath: string | undefined): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }

  isImage(filePath: string | undefined): boolean {
    return (
      !!filePath &&
      (filePath.toLowerCase().endsWith(".jpg") ||
        filePath.toLowerCase().endsWith(".jpeg") ||
        filePath.toLowerCase().endsWith(".png") ||
        filePath.toLowerCase().endsWith(".webp") ||
        filePath.toLowerCase().endsWith(".gif") ||
        filePath.toLowerCase().endsWith(".svg"))
    );
  }

  isPDF(filePath: string | undefined): boolean {
    return !!filePath && filePath.toLowerCase().endsWith(".pdf");
  }

  getPDFs(data: Publication[]): Publication[] {
    return data.filter(d => this.isPDF(d.filePath));
  }

  onSearch(): void {
    const query = this.searchText.trim().toLowerCase();
    this.filteredPublicationData = this.getPDFs(this.publicationdata).filter(pdf =>
      pdf.title?.toLowerCase().includes(query),
    );
  }

  resetSearch(): void {
    this.searchText = "";
    this.filteredPublicationData = this.getPDFs(this.publicationdata);
  }

  onSearchChange(value: string): void {
    if (!value.trim()) {
      this.resetSearch(); // input is empty, reset results
    }
  }
}
