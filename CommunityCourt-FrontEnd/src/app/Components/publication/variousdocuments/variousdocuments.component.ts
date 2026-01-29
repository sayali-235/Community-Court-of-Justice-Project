import { Component } from "@angular/core";
import { APP_CONSTANTS } from "../../../constants";
import { CommanAlert } from "../../../commonFunctions";
import { AuthService } from "../../../Services/auth/auth.service";
import { MultimediaService } from "../../../Services/multimedia.service";
import { Publication } from "../../../Model/publication/publication";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { Multimedia } from "../../../Model/multimedia";
import { LegalResourceService } from "../../../Services/Legalresource/legal-resource.service";
import { Legalresource } from "../../../Model/Legalresource/legalresource";
import { NgxPaginationModule } from "ngx-pagination";
@Component({
  selector: "app-variousdocuments",
  standalone: true,
  imports: [FormsModule, CommonModule, NgxPaginationModule],
  templateUrl: "./variousdocuments.component.html",
  styleUrl: "./variousdocuments.component.css",
})
export class VariousdocumentsComponent {
  page: number = 1;
  itemsPerPage: number = 10;
  documents: Multimedia[] = [];
  publicationdata: Publication[] = [];
  language: number = 1;
  authToken: string | null = null;
  filteredDocuments: Multimedia[] = [];
  searchText: string = "";

  constructor(
    private multimediaService: MultimediaService,
    private authService: AuthService,
    private legalresourceservice: LegalResourceService,
  ) {}

  ngOnInit(): void {
    // this.getAllMultimdeia();
    this.getAllPublication();
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    this.language = parseInt(localStorage.getItem("language") || "1");
    this.multimediaService.getPublicationByType("various_documents").subscribe({
      next: data => {
        this.publicationdata = data; // 👈 Fix here
        console.log({ publicationdata: this.publicationdata });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  getImageUrl(imagePath: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }

  // getAllMultimdeia() {
  //   this.multimediaService.getMultimedia().subscribe(docs => {
  //     this.documents = docs;
  //     this.filteredDocuments = [...docs];
  //   });
  // }

  getAllPublication() {
    this.multimediaService.getAllPublication(this.searchText).subscribe(docs => {
      this.documents = docs;
      this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
    });
  }

  checkInput() {
    if (!this.searchText || this.searchText.trim() === "") {
      this.getAllPublication();
    }
  }

  onSearch() {
    const text = this.searchText.trim().toLowerCase();

    if (!text) {
      // If no search text, show all PDFs
      this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
    } else {
      // Search only within PDF documents
      this.filteredDocuments = this.documents.filter(
        doc => this.isPDF(doc.filePath) && doc.title?.toLowerCase().includes(text),
      );
    }
  }

  download(filePath: string): void {
    if (!filePath) {
      console.warn("File path is missing.");
      return;
    }

    const fileName = filePath.split("/").pop();
    if (!fileName) {
      console.warn("Filename could not be extracted.");
      return;
    }

    this.legalresourceservice.downloadFile(fileName).subscribe({
      next: (blob: Blob) => {
        const downloadUrl = window.URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = downloadUrl;
        a.download = fileName;
        a.click();
        URL.revokeObjectURL(downloadUrl);
      },
      error: err => {
        console.error("Download failed:", err);
      },
    });
  }

  isPDF(filePath: string | undefined): boolean {
    return !!filePath && filePath.toLowerCase().endsWith(".pdf");
  }
}
