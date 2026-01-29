import { Component } from "@angular/core";
import { Publication } from "../../../Model/publication/publication";
import { MultimediaService } from "../../../Services/multimedia.service";
import { CommanAlert } from "../../../commonFunctions";
import { APP_CONSTANTS } from "../../../constants";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { AuthService } from "../../../Services/auth/auth.service";
import { MatTooltip } from "@angular/material/tooltip";
import { TranslateModule } from "@ngx-translate/core";
import { Multimedia } from "../../../Model/multimedia";

@Component({
  selector: "app-publication",
  standalone: true,
  imports: [FormsModule, CommonModule, TranslateModule],
  templateUrl: "./publication.component.html",
  styleUrl: "./publication.component.css",
})
export class PublicationComponent {
  publicationdata: Publication[] = [];
  filteredPublicationData: Publication[] = [];
  language: number = 1;
  authToken: string | null = null;
  searchText: string = "";
  documents: Multimedia[] = [];
  filteredDocuments: Multimedia[] = [];

  constructor(
    private multimediaService: MultimediaService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.language = parseInt(localStorage.getItem("language") || "1");

    this.multimediaService.getAllPublication(this.searchText, "law_report").subscribe({
      next: data => {
        this.publicationdata = data;
        this.filteredPublicationData = this.getPDFs(data);
        this.documents = data;
        this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
        console.log({ law_report: data });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  getAllPublication() {
    this.multimediaService.getAllPublication(this.searchText, "law_report").subscribe({
      next: data => {
        this.documents = data;
        this.filteredPublicationData = this.getPDFs(data);

        this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
        console.log({ documents: this.documents });
        console.log({ filteredDocuments: this.filteredDocuments });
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
    this.getAllPublication(); // This will fetch all data with empty searchText
  }

  onSearchChange(value: string): void {
    if (!value.trim()) {
      this.resetSearch(); // input is empty, reset results
    }
  }
}
