import { Component } from "@angular/core";
import { LegalResourceService } from "../../../../Services/Legalresource/legal-resource.service";
import { Legalresource } from "../../../../Model/Legalresource/legalresource";
import { APP_CONSTANTS } from "../../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { AuthService } from "../../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-ractificationstatus",
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: "./ractificationstatus.component.html",
  styleUrl: "./ractificationstatus.component.css",
})
export class RactificationstatusComponent {
  legalResources: Legalresource[] = [];
  authToken: string | null = null;
  pageType = "Ratification status";
  selectedLanguageId: number = 1;

  constructor(
    private legalResourceService: LegalResourceService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    const langFromStorage = localStorage.getItem("language");
    const parsedLang = Number(langFromStorage);
    this.selectedLanguageId = isNaN(parsedLang) || parsedLang === 0 ? 1 : parsedLang;

    this.getContentByPageType();
  }

  getContentByPageType(): void {
    this.legalResourceService.getLegalResourceContentByPageType(this.pageType).subscribe({
      next: (response: Legalresource[] | Legalresource) => {
        const resources = Array.isArray(response) ? response : [response];
        this.legalResources = resources.filter(res => res.languageId === this.selectedLanguageId);
      },
      error: error => {
        console.error("Error fetching legal resource content:", error);
      },
    });
  }

  getImageUrl(imagePath: string | undefined): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }
}
