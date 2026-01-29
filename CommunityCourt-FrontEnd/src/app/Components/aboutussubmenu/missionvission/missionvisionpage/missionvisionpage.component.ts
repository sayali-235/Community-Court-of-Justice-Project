import { Component, OnInit, OnDestroy } from "@angular/core";
import { AboutusService } from "../../../../Services/aboutus.service";
import { ActivatedRoute, Router } from "@angular/router";
import { Aboutuscontent } from "../../../../Model/aboutuscontent";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { APP_CONSTANTS } from "../../../../constants";
import { AuthService } from "../../../../Services/auth/auth.service";
import { Subscription } from "rxjs";
import { LangChangeEvent, TranslateModule, TranslateService } from "@ngx-translate/core";

@Component({
  selector: "app-missionvisionpage",
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: "./missionvisionpage.component.html",
  styleUrls: ["./missionvisionpage.component.css"],
})
export class MissionvisionpageComponent implements OnInit, OnDestroy {
  mission: string = "";
  vision: string = "";
  missiontitle: string = "";
  visiontitle: string = "";
  corevaluetitle: string = "";
  coreValues: string[] = [];
  otherSections: { title: string; content: string; type: "text" | "html"; imageUrl?: string }[] =
    [];
  authToken: string | null = null;
  menuId: number = 10;
  languageId: number = 1;
  private langChangeSubscription!: Subscription;

  constructor(
    private aboutusService: AboutusService,
    private router: Router,
    private authService: AuthService,
    private route: ActivatedRoute,
    private translate: TranslateService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.authToken = this.authService.getToken();
    this.languageId = parseInt(localStorage.getItem("language") || "1");

    // 👇 Listen to changes in query params (e.g. submenu click)
    this.route.queryParams.subscribe(params => {
      const id = params["id"];
      if (id) {
        this.menuId = +id;
        this.loadAboutUsContent(this.menuId, this.languageId);
      } else {
        console.warn("Menu ID not found in query parameters.");
      }
    });

    // 👇 Listen to language changes
    this.langChangeSubscription = this.translate.onLangChange.subscribe(
      (event: LangChangeEvent) => {
        this.languageId = parseInt(localStorage.getItem("language") || "1");
        console.log("language change id", this.languageId);

        // Reload content on language change
        this.loadAboutUsContent(this.menuId, this.languageId);
      },
    );
  }

  loadAboutUsContent(menuId: number, languageId: number): void {
    this.aboutusService.getAboutUsContentByMenusId(menuId).subscribe(
      res => {
        console.log("load", res);

        // Reset content variables
        this.mission = "";
        this.vision = "";
        this.missiontitle = "";
        this.visiontitle = "";
        this.corevaluetitle = "";
        this.coreValues = [];
        this.otherSections = [];

        // Filter content by language
        const filtered = res.filter((item: any) => item.languageId === languageId);
        if (filtered.length > 0) {
          // Process content for the selected language
          filtered.forEach(content => {
            const title = content.title?.trim() ?? "";
            const rawContent = content.content ?? "";

            // Check and categorize content based on title
            if (title === "Mission" || title === "Mission" || title === "Missão") {
              this.missiontitle = title;
              this.mission = rawContent;
            } else if (title === "vision" || title === "Vision" || title === "Visão") {
              this.vision = rawContent;
              this.visiontitle = title;
            } else if (
              title === "Core Values" ||
              title === "corevalues" ||
              title === "Valeurs fondamentales" ||
              title === "Valores Fundamentais"
            ) {
              this.corevaluetitle = title;
              this.coreValues = rawContent.split(/\r?\n/).filter(line => line.trim() !== "");
            } else {
              const type = /<.*?>/.test(rawContent) ? "html" : "text";
              const imagePath = content.imagePath;

              this.otherSections.push({
                title: content.title ?? "",
                content: rawContent,
                type,
                imageUrl: imagePath ? this.getImageUrl(imagePath) : undefined,
              });
            }
          });
        } else {
          // If selected language has no content, fallback to English (languageId = 1)
          const fallback = res.filter((item: any) => item.languageId === 1);
          fallback.forEach(content => {
            const title = content.title?.trim() ?? "";
            const rawContent = content.content ?? "";

            if (title === "Mission" || title === "Mission" || title === "Missão") {
              this.missiontitle = title;
              this.mission = rawContent;
            } else if (title === "vision" || title === "Vision" || title === "Visão") {
              this.vision = rawContent;
              this.visiontitle = title;
            } else if (
              title === "Core Values" ||
              title === "corevalues" ||
              title === "Valeurs fondamentales" ||
              title === "Valores Fundamentais"
            ) {
              this.corevaluetitle = title;
              this.coreValues = rawContent.split(/\r?\n/).filter(line => line.trim() !== "");
            } else {
              const type = /<.*?>/.test(rawContent) ? "html" : "text";
              const imagePath = content.imagePath;

              this.otherSections.push({
                title: content.title ?? "",
                content: rawContent,
                type,
                imageUrl: imagePath ? this.getImageUrl(imagePath) : undefined,
              });
            }
          });
        }
      },
      err => {
        console.error("Failed to load About Us content:", err);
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
