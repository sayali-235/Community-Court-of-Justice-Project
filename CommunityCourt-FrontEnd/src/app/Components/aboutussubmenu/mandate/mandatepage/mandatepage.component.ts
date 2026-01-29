import { Component, OnInit, OnDestroy } from "@angular/core";
import { ActivatedRoute } from "@angular/router";
import { AboutusService } from "../../../../Services/aboutus.service";
import { Aboutuscontent } from "../../../../Model/aboutuscontent";
import { CommonModule } from "@angular/common";
import { HttpClientModule } from "@angular/common/http";
import { APP_CONSTANTS } from "../../../../constants";
import { AuthService } from "../../../../Services/auth/auth.service";
import { TranslateService, LangChangeEvent, TranslateModule } from "@ngx-translate/core";
import { Subscription } from "rxjs";

@Component({
  selector: "app-mandatepage",
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: "./mandatepage.component.html",
  styleUrls: ["./mandatepage.component.css"],
})
export class MandatepageComponent implements OnInit, OnDestroy {
  contentData: Aboutuscontent[] = [];
  menuId: number = 10;
  languageId: number = 1;
  baseUrl: string = APP_CONSTANTS.apiBaseUrl;
  authToken: string | null = null;

  private langChangeSubscription!: Subscription;

  constructor(
    private route: ActivatedRoute,
    private aboutUsService: AboutusService,
    private authService: AuthService,
    private translate: TranslateService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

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
        console.log(res);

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

  getSectionLetter(index: number): string {
    return String.fromCharCode(65 + index);
  }

  ngOnDestroy(): void {
    if (this.langChangeSubscription) {
      this.langChangeSubscription.unsubscribe();
    }
  }
}
