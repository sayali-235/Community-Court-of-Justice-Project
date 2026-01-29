import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { Router } from "@angular/router";
import { Multimedia } from "../../../Model/multimedia";
import { MultimediaService } from "../../../Services/homepage/multimedia.service";
import { APP_CONSTANTS } from "../../../constants";
import { AuthService } from "../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-mediapage",
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: "./mediapage.component.html",
  styleUrl: "./mediapage.component.css",
})
export class MediapageComponent implements OnInit {
  Events: Multimedia[] = [];
  visibleEvents: Multimedia[] = [];
  showAllEvents: boolean = false;
  authToken: string | null = null;
  languageId: number = 1;

  constructor(
    private router: Router,
    private mediaService: MultimediaService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.authToken = this.authService.getToken();
    this.languageId = parseInt(localStorage.getItem("language") || "1");
    this.getmedia();
  }

  getmedia(): void {
    this.mediaService.getMultimedia().subscribe(res => {
      const currentLangId = this.languageId;

      // First try filtering by selected language
      let filtered = res.filter(item => item.languageId === currentLangId);

      // If no results, fall back to English (languageId = 1)
      if (filtered.length === 0 && currentLangId !== 1) {
        filtered = res.filter(item => item.languageId === 1);
        console.warn("No entries found for selected language. Falling back to English.");
      }

      // Group by title and prioritize images
      const groupedByTitle = new Map<string, Multimedia>();

      for (const item of filtered) {
        if (!item.title) continue;

        const existing = groupedByTitle.get(item.title);

        if (!existing || (item.fileType === "image" && existing.fileType !== "image")) {
          groupedByTitle.set(item.title, item);
        }
      }

      this.Events = Array.from(groupedByTitle.values());
      this.getVisibleEvents();

      console.log(
        `Showing ${this.Events.length} entries for languageId=${filtered[0]?.languageId || currentLangId}`,
        this.Events,
      );
    });
  }

  getVisibleEvents() {
    this.visibleEvents = this.showAllEvents ? this.Events : this.Events.slice(0, 2);
  }

  loadMoreEvents() {
    this.showAllEvents = true;
    this.getVisibleEvents();
  }

  getImageUrl(imagePath: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }

  openEvent(eventKey: string) {
    this.router.navigate(["/media-files", eventKey]);
  }
}
