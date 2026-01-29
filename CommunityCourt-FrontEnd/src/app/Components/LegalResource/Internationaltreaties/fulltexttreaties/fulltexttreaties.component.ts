import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { LegalResourceService } from "../../../../Services/Legalresource/legal-resource.service";
import { Legalresource } from "../../../../Model/Legalresource/legalresource";
import { RouterModule, ActivatedRoute } from "@angular/router";
import { AuthService } from "../../../../Services/auth/auth.service";
import { APP_CONSTANTS } from "../../../../constants";
import { FormsModule } from "@angular/forms";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-fulltexttreaties",
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, TranslateModule],
  templateUrl: "./fulltexttreaties.component.html",
  styleUrls: ["./fulltexttreaties.component.css"],
})
export class FulltexttreatiesComponent implements OnInit {
  legalResources: Legalresource[] = [];
  content: string = "";
  pdfResources: Legalresource[] = [];
  pageType = "Full-Text Treaties";
  authToken: string | null = null;
  menuId: number | null = null;
  selectedLanguageId: number = 1;

  constructor(
    private legalResourceService: LegalResourceService,
    private authService: AuthService,
    private route: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    this.authToken = this.authService.getToken();
    const langFromStorage = localStorage.getItem("language");
    const parsedLang = Number(langFromStorage);
    this.selectedLanguageId = isNaN(parsedLang) || parsedLang === 0 ? 1 : parsedLang;
    this.route.queryParams.subscribe(params => {
      const id = params["id"];
      this.menuId = id ? +id : null;

      this.getContent();
    });
  }

  getContent(): void {
    this.legalResourceService.getLegalResource().subscribe({
      next: (response: Legalresource[]) => {
        const filtered = response.filter(
          res => res.pageType === this.pageType && res.languageId === this.selectedLanguageId,
        );

        this.legalResources = filtered;

        const contentResource = filtered.find(res => res.content?.trim());
        this.content = contentResource?.content || "";

        this.pdfResources = filtered.filter(res => this.isPdfFile(res.fileUrl));
      },
      error: error => {
        console.error("Error fetching legal resources:", error);
      },
    });
  }

  download(resource: Legalresource): void {
    const fileUrl = resource.fileUrl;
    if (!fileUrl) return;

    const fileName = this.getFileName(fileUrl);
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
    return fileUrl?.split("/").pop() || "";
  }

  getDirectPdfUrl(filePath?: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${filePath}`;
  }

  isPdfFile(fileUrl?: string): boolean {
    return !!fileUrl && fileUrl.toLowerCase().endsWith(".pdf");
  }
}
