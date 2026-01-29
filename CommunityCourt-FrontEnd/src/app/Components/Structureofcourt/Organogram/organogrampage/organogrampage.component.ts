import { Component, OnInit } from "@angular/core";
import { Causeorganogram } from "../../../../Model/structureofcourt/causeorganogram";
import { CauseorganogramService } from "../../../../Services/causeorganogram.service";
import { APP_CONSTANTS } from "../../../../constants";
import { CommonModule } from "@angular/common";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";
import { AuthService } from "../../../../Services/auth/auth.service";

@Component({
  selector: "app-organogrampage",
  standalone: true,
  imports: [CommonModule],
  templateUrl: "./organogrampage.component.html",
  styleUrls: ["./organogrampage.component.css"],
})
export class OrganogrampageComponent implements OnInit {
  structureContentList: Causeorganogram[] = [];
  authToken: string | null = null;
  selectedLanguageId: number = 1;
  constructor(
    private causeService: CauseorganogramService,
    private sanitizer: DomSanitizer,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.authToken = this.authService.getToken();
    // Get selected language from localStorage
    const lang = Number(localStorage.getItem("language"));
    this.selectedLanguageId = isNaN(lang) || lang === 0 ? 1 : lang;

    // Load filtered content
    this.loadOrganogramContent();
  }

  loadOrganogramContent(): void {
    this.causeService.getCauseOrganogram("Organogram").subscribe({
      next: data => {
        this.structureContentList = data.filter(
          item => item.languageId === this.selectedLanguageId,
        );
      },
      error: err => {
        console.error("Error loading structure content", err);
      },
    });
  }

  getSafePdfUrl(filePath: string): SafeResourceUrl {
    return this.sanitizer.bypassSecurityTrustResourceUrl(`${APP_CONSTANTS.apiBaseUrl}/${filePath}`);
  }

  getDirectPdfUrl(filePath: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${filePath}`;
  }
}
