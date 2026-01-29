import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { LangChangeEvent, TranslateModule, TranslateService } from "@ngx-translate/core";
import { Aboutuscontent } from "../../../../Model/aboutuscontent";
import { AboutusService } from "../../../../Services/aboutus.service";
import { APP_CONSTANTS } from "../../../../constants";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { AuthService } from "../../../../Services/auth/auth.service";
import { Subscription } from "rxjs";

@Component({
  selector: "app-basictextpage",
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
  templateUrl: "./basictextpage.component.html",
  styleUrl: "./basictextpage.component.css",
})
export class BasictextpageComponent {
  contentData: Aboutuscontent[] = [];
  menuId: number = 10;
  languageId: number = 1;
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
    console.log("menuid", menuId);

    this.aboutUsService.getAboutUsContentByMenusId(menuId).subscribe(
      res => {
        console.log("all data", res);

        // ✅ Filter by both menuId and languageId
        const filtered = res.filter((item: any) => item.languageId === languageId);

        console.log("filtered data", filtered);

        if (filtered.length > 0) {
          this.contentData = filtered;
        } else {
          // 🔁 Fallback to English content (languageId = 1)
          const fallback = res.filter(
            (item: any) => item.menuId === menuId && item.languageId === 1,
          );
          this.contentData = fallback;
        }
      },
      err => {
        console.error("Error loading About Us content", err);
      },
    );
  }

  getImageUrl(imagePath: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }

  ngOnDestroy(): void {
    if (this.langChangeSubscription) {
      this.langChangeSubscription.unsubscribe();
    }
  }
}
