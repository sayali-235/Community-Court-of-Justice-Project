import { Component } from "@angular/core";
import { AboutusService } from "../../../../Services/aboutus.service";
import { APP_CONSTANTS } from "../../../../constants";
import { CommanAlert } from "../../../../commonFunctions";
import { LangChangeEvent, TranslateModule, TranslateService } from "@ngx-translate/core";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { CommonModule } from "@angular/common";
import { Aboutuscontent } from "../../../../Model/aboutuscontent";
import { AuthService } from "../../../../Services/auth/auth.service";
import { Subscription } from "rxjs";

@Component({
  selector: "app-practicalinfopage",
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
  templateUrl: "./practicalinfopage.component.html",
  styleUrl: "./practicalinfopage.component.css",
})
export class PracticalinfopageComponent {
  contentData: Aboutuscontent[] = [];
  menuId: number = 10;
  languageId: number = 1;
  baseUrl: string = APP_CONSTANTS.apiBaseUrl;
  authToken: string | null = null;
  private langChangeSubscription!: Subscription;

  constructor(
    private aboutUsService: AboutusService,
    private route: ActivatedRoute,
    private authService: AuthService,
    private translate: TranslateService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    // ✅ Immediately check if token is available after refresh
    this.authToken = this.authService.getToken();

    this.languageId = parseInt(localStorage.getItem("language") || "1");
    const id = this.route.snapshot.queryParamMap.get("id");
    if (id) {
      this.menuId = +id;
      this.fetchContent(this.menuId, this.languageId);
    } else {
      console.warn("Menu ID not found in query parameters.");
    }
    // ✅ Listen for language changes
    this.langChangeSubscription = this.translate.onLangChange.subscribe(
      (event: LangChangeEvent) => {
        this.languageId = parseInt(localStorage.getItem("language") || "1");
        this.fetchContent(this.menuId, this.languageId);
      },
    );
  }

  fetchContent(menuId: number, languageId: number): void {
    this.aboutUsService.getAboutUsContentByMenusId(menuId).subscribe(
      res => {
        // Try loading content in selected language
        const filtered = res.filter((item: any) => item.languageId === languageId);
        if (filtered.length > 0) {
          this.contentData = filtered;
        } else {
          // If selected language has no content, fallback to English (languageId = 1)
          const fallback = res.filter((item: any) => item.languageId === 1);
          this.contentData = fallback;
        }
      },
      err => {
        console.error("Error loading About Us content", err);
      },
    );
  }

  getImageUrl(imagePath: string): string {
    return `${this.baseUrl}/${imagePath}`;
  }

  ngOnDestroy(): void {
    if (this.langChangeSubscription) {
      this.langChangeSubscription.unsubscribe();
    }
  }
}
