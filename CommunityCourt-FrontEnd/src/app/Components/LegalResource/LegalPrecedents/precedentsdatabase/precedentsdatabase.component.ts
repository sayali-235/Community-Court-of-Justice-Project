import { Component } from "@angular/core";
import { LegalResourceService } from "../../../../Services/Legalresource/legal-resource.service";
import { Legalresource } from "../../../../Model/Legalresource/legalresource";
import { AuthService } from "../../../../Services/auth/auth.service";
import { APP_CONSTANTS } from "../../../../constants";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { FormsModule } from "@angular/forms";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-precedentsdatabase",
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, TranslateModule],
  templateUrl: "./precedentsdatabase.component.html",
  styleUrl: "./precedentsdatabase.component.css",
})
export class PrecedentsdatabaseComponent {
  legalResources: Legalresource[] = [];
  pageType = "Precedent Database";
  authToken: string | null = null;
  selectedLanguageId: number = 1; // default language

  constructor(
    private legalResourceService: LegalResourceService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.authToken = this.authService.getToken();

    // Get language from localStorage or default to 1
    const langFromStorage = localStorage.getItem("language");
    const parsedLang = Number(langFromStorage);
    this.selectedLanguageId = isNaN(parsedLang) || parsedLang === 0 ? 1 : parsedLang;

    this.getContentByPageType();
  }

  getContentByPageType(): void {
    this.legalResourceService.getLegalResourceContentByPageType(this.pageType).subscribe({
      next: (response: Legalresource[] | Legalresource) => {
        const resources = Array.isArray(response) ? response : [response];

        // Filter by selected language
        this.legalResources = resources.filter(res => res.languageId === this.selectedLanguageId);

        console.log("Legal Resources (filtered by language):", this.legalResources);
      },
      error: error => {
        console.error("Error fetching legal resource content:", error);
      },
    });
  }

  download(resource: Legalresource): void {
    const fileUrl = resource.fileUrl;

    if (!fileUrl) {
      console.warn("File URL is missing.");
      return;
    }

    const fileName = fileUrl.split("/").pop();
    if (!fileName) {
      console.warn("Filename could not be extracted.");
      return;
    }

    this.legalResourceService.downloadFile(fileName).subscribe({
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

  getFileName(fileUrl: string | undefined): string {
    if (!fileUrl) return "";
    return fileUrl.split("/").pop() || "";
  }

  getImageUrl(imagePath: string | undefined): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }

  isImage(fileUrl: string | undefined): boolean {
    if (!fileUrl) return false;
    return /\.(jpg|jpeg|png|svg|gif)$/i.test(fileUrl);
  }

  isPdf(fileUrl: string | undefined): boolean {
    if (!fileUrl) return false;
    return /\.pdf$/i.test(fileUrl);
  }
}
