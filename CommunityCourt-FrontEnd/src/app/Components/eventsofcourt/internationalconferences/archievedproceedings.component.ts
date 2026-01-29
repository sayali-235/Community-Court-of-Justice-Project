import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { AuthService } from "../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";
import { APP_CONSTANTS } from "../../../constants";
import { NgxPaginationModule } from "ngx-pagination";
import { EventService } from "../../../Services/event/event.service";
import { Events } from "../../../Model/event/events.model";

@Component({
  selector: "app-archievedproceedings",
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule, NgxPaginationModule],
  templateUrl: "./archievedproceedings.component.html",
  styleUrl: "./archievedproceedings.component.css",
})
export class ArchievedproceedingsComponent {
  data: Events[] = [];
  isarchived: boolean = false;
  itemsPerPage = 6;
  currentPage = 1;
  authToken: string | null = null;
  localLanguageId: number = 1;
  selectedTab: "international" | "archived" = "international";

  constructor(
    private authService: AuthService,
    private eventService: EventService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.localLanguageId = parseInt(localStorage.getItem("language") || "1");

    this.authToken = this.authService.getToken();
    this.loadArchievedProceedings();
  }

  loadArchievedProceedings() {
    this.isarchived = false;
    this.eventService.getAllEventsByType("International Conference").subscribe(res => {
      const filtered = res.filter(item => item.languageId == this.localLanguageId);

      if (filtered.length > 0) {
        this.data = filtered;
      } else {
        this.data = res.filter(item => item.languageId == 1);
      }
    });
  }

  fetchArchivedProceedings() {
    this.isarchived = true;
    this.eventService.getAllArchievedProceedings().subscribe(res => {
      const filtered = res.filter(item => item.languageId == this.localLanguageId);

      if (filtered.length > 0) {
        this.data = filtered;
      } else {
        this.data = res.filter(item => item.languageId == 1);
      }
    });
  }

  selectTab(tab: "international" | "archived"): void {
    this.selectedTab = tab;

    if (tab === "international") {
      this.loadArchievedProceedings();
    } else {
      this.fetchArchivedProceedings();
    }
  }

  get totalPages(): number {
    return Math.ceil(this.data.length / this.itemsPerPage);
  }

  get paginatedItems() {
    const start = (this.currentPage - 1) * this.itemsPerPage;
    return this.data.slice(start, start + this.itemsPerPage);
  }

  getfilepath(filepath: string | undefined | null) {
    console.log("file path", filepath);

    return `${APP_CONSTANTS.apiBaseUrl}/${filepath}`;
  }

  goToPage(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
    }
  }
}
