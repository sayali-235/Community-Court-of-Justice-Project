import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { Legalresource } from "../../../Model/Legalresource/legalresource";
import { LegalResourceService } from "../../../Services/Legalresource/legal-resource.service";
import { AuthService } from "../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-courtrules",
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: "./courtrules.component.html",
  styleUrls: ["./courtrules.component.css"],
})
export class CourtrulesComponent implements OnInit {
  legalResources: Legalresource[] = [];
  selectedLanguageId: number = 1;
  authToken: string | null = null;

  constructor(
    private legalResourceService: LegalResourceService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authToken = this.authService.getToken();

    const storedLang = localStorage.getItem("language");
    const parsedLang = Number(storedLang);
    this.selectedLanguageId = isNaN(parsedLang) || parsedLang === 0 ? 1 : parsedLang;

    this.getLegalResourcesByPageType("Court Rules");
  }

  getLegalResourcesByPageType(pageType: string): void {
    this.legalResourceService.getLegalResourceContentByPageType("Court Rules").subscribe({
      next: (response: Legalresource | Legalresource[]) => {
        const resources = Array.isArray(response) ? response : [response];
        this.legalResources = resources.filter(res => res.languageId === this.selectedLanguageId);
      },
      error: error => {
        console.error(`Error fetching legal resources for ${pageType}:`, error);
      },
    });
  }
}
