import { Component, OnInit } from "@angular/core";
import { EventService } from "../../../Services/event/event.service";
import { AddEventDto } from "../../../Model/event/add-event.dto";
import { Events } from "../../../Model/event/events.model";
import { APP_CONSTANTS } from "../../../constants";
import { CommonModule } from "@angular/common";
import { NgxPaginationModule } from "ngx-pagination";
import { AuthService } from "../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";
@Component({
  selector: "app-externalcourtsessions",
  standalone: true,
  imports: [CommonModule, NgxPaginationModule, TranslateModule],
  templateUrl: "./externalcourtsessions.component.html",
  styleUrl: "./externalcourtsessions.component.css",
})
export class ExternalcourtsessionsComponent implements OnInit {
  sessionData: Events[] = [];
  page: number = 1;
  itemsPerPage: number = 4;
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  authToken: string | null = null;

  isImage(fileUrl: string | null | undefined): boolean {
    if (!fileUrl) return false;
    const imageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    return imageExtensions.some(ext => fileUrl.toLowerCase().endsWith(ext));
  }

  constructor(
    public eventService: EventService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authToken = this.authService.getToken();
    this.loadExternalSessions();
  }
  loadExternalSessions(): void {
    this.eventService.getAllEventsByType("Conference").subscribe({
      next: data => {
        this.sessionData = data;
        this.sessionData.forEach(session => {
          console.log("Case Title:", session.case?.title ?? "No case title found");
        });
      },
      error: err => {
        console.error("Failed to fetch external court sessions:", err);
      },
    });
  }

  getSectionLetter(index: number): string {
    return String.fromCharCode(65 + index);
  }
}
