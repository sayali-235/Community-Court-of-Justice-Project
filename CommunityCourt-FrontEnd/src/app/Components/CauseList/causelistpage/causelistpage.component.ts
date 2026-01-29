import { Component } from "@angular/core";
import { Causeorganogram } from "../../../Model/structureofcourt/causeorganogram";
import { CauseorganogramService } from "../../../Services/causeorganogram.service";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";
import { AuthService } from "../../../Services/auth/auth.service";
import { APP_CONSTANTS } from "../../../constants";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { FormsModule } from "@angular/forms";

@Component({
  selector: "app-causelistpage",
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: "./causelistpage.component.html",
  styleUrl: "./causelistpage.component.css",
})
export class CauselistpageComponent {
  causeList: Causeorganogram[] = [];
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
    const lang = Number(localStorage.getItem("language"));
    this.selectedLanguageId = isNaN(lang) || lang === 0 ? 1 : lang;

    this.loadCauseList();
  }

  loadCauseList(): void {
    this.causeService.getCauseOrganogram("CauseList").subscribe({
      next: data => {
        this.causeList = data.filter(item => item.languageId === this.selectedLanguageId);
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
