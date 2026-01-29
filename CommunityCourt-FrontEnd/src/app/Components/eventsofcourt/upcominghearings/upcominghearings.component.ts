import { Component, ViewChild } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { CalendarOptions } from "@fullcalendar/core/index.js";
import dayGridPlugin from "@fullcalendar/daygrid";
import timeGridPlugin from "@fullcalendar/timegrid";
import interactionPlugin from "@fullcalendar/interaction";
import { CommonModule } from "@angular/common";
import { FullCalendarComponent, FullCalendarModule } from "@fullcalendar/angular";
import { AuthService } from "../../../Services/auth/auth.service";
import { TranslateModule } from "@ngx-translate/core";
import { EventService } from "../../../Services/event/event.service";
import { Router } from "@angular/router";
@Component({
  selector: "app-upcominghearings",
  standalone: true,
  imports: [FormsModule, CommonModule, FullCalendarModule, TranslateModule],
  templateUrl: "./upcominghearings.component.html",
  styleUrl: "./upcominghearings.component.css",
})
export class UpcominghearingsComponent {
  @ViewChild("calendarRef") calendarComponent!: FullCalendarComponent;
  authToken: string | null = null;
  currentView: string = "dayGridMonth";
  selectedLanguageId: number = 1;

  months = [
    "January",
    "February",
    "March",
    "April",
    "May",
    "June",
    "July",
    "August",
    "September",
    "October",
    "November",
    "December",
  ];
  years: number[] = [];
  selectedMonth = new Date().getMonth();
  selectedYear = new Date().getFullYear();

  constructor(
    private authService: AuthService,
    private eventService: EventService,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.authToken = this.authService.getToken();
    const storedLang = localStorage.getItem("language");
    const parsedLang = Number(storedLang);
    this.selectedLanguageId = isNaN(parsedLang) || parsedLang === 0 ? 1 : parsedLang;
    this.initYearList();
    this.loadEvents();
  }

  initYearList() {
    const currentYear = new Date().getFullYear();
    for (let i = currentYear - 10; i <= currentYear + 10; i++) {
      this.years.push(i);
    }
  }

  onDateChange() {
    const selectedDate = new Date(this.selectedYear, this.selectedMonth, 1);
    const calendarApi = this.calendarComponent.getApi();
    calendarApi.gotoDate(selectedDate);
  }

  calendarOptions: CalendarOptions = {
    initialView: "dayGridMonth",
    headerToolbar: {
      left: "prev,next",
      center: "title",
      right: "dayGridMonth,timeGridWeek,timeGridDay",
    },
    plugins: [dayGridPlugin, timeGridPlugin, interactionPlugin],
    events: [],
    titleFormat: { year: "numeric", month: "long" },

    viewDidMount: arg => {
      this.currentView = arg.view.type;
    },

    datesSet: arg => {
      const viewDate = new Date(arg.view.currentStart);
      this.selectedMonth = viewDate.getMonth();
      this.selectedYear = viewDate.getFullYear();
    },

    eventClick: info => {
      const caseId = info.event.extendedProps["caseId"];
      const eventId = info.event.id;

      if (caseId && eventId) {
        this.router.navigate(["/case-details"], {
          queryParams: {
            id: caseId,
            "event-id": eventId,
          },
        });
      }
    },
  };

  loadEvents(): void {
    this.eventService.getallEvents().subscribe({
      next: events => {
        const calendarEvents = events
          .filter(e => e.eventDate && e.languageId === this.selectedLanguageId)
          .map(e => ({
            title: e.title,
            start: e.eventDate!,
            caseId: e.case_Id,
            id: e.id.toString(),
          }));

        this.calendarOptions = {
          ...this.calendarOptions,
          events: calendarEvents,
        };
      },
      error: err => {
        console.error("Failed to fetch events:", err);
      },
    });
  }
}
