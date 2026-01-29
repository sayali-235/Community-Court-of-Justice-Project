import { Component } from "@angular/core";
import { CaseService } from "../../Services/case/case.service";
import { ActivatedRoute, Router } from "@angular/router";
import { CommanAlert } from "../../commonFunctions";
import { APP_CONSTANTS } from "../../constants";
import { Case } from "../../Model/Casesanddecision/case";
import { CommonModule } from "@angular/common";
import { EventService } from "../../Services/event/event.service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-case-details",
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: "./case-details.component.html",
  styleUrl: "./case-details.component.css",
})
export class CaseDetailsComponent {
  caseId: number = 0;
  eventId: number = 0;
  caseDetails: Case = {};
  partiesInvolved: string[] = [];
  eventDate: any = "";
  /**
   * {
    "id": 77,
    "title": "Lieutenant Colonel Silas Jock Santoi VS Federal Republic of Nigeria",
    "caseNumber": "C13",
    "filedDate": "2023-06-16",
    "natureOfCase": "Violation of Plaintiff’s Human Right",
    "status": "completed",
    "decisionDate": "2025-03-12",
    "languageId": 1,
    "languageName": null,
    "country": "Belin",
    "judgeRapporteur": "Mohamed Morul",
    "legalIssues": "Whether the defendant violated terms of the employment contract",
    "suitNumber": "ECW/CCJ/APP/01/19",
    "partiesInvolved": "Lieutenant Colonel Silas Jock Santoi VS Federal Republic of Nigeria",
    "documentPath": "Uploads/PDFs/4-Judgement-ABAYOMI-BABALOLA-V-REPUBLIC-OF-COTE-DIVOIRE-26-22-JUDGEMENT-ENGLISH_1_20250604115106.pdf",
    "judicialNumber": "ECW/CCJ/APP/17/2018",
    "content": "Lieutenant Colonel Silas Jock Santoi VS Federal Republic of Nigeria",
    "decisionNumber": "ECW/CCJ/APP/31/17",
    "typeofDecision": "Ruling",
    "updatedAt": "2025-06-04"
}
   */

  constructor(
    private caseService: CaseService,
    private route: ActivatedRoute,
    private router: Router,
    private eventService: EventService,
  ) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(qParams => {
      this.caseId = parseInt(qParams.get("id") || "0");
      this.eventId = parseInt(qParams.get("event-id") || "0");

      if (this.caseId === 0 || this.eventId === 0) {
        this.router.navigate(["/"]);
      } else {
        this.caseService.getCaseById(this.caseId).subscribe({
          next: response => {
            console.log({ caseResponse: response });
            this.caseDetails = response;
            console.log({ "this.caseDetails": this.caseDetails });
            if (response?.partiesInvolved) {
              const partiesInvolvedText = response.partiesInvolved.replace(/vs/gi, "vs");
              this.partiesInvolved = partiesInvolvedText.split(" vs ");
            }

            this.eventService.getEventById(this.eventId).subscribe({
              next: eventResponse => {
                console.log({ eventResponse });
                this.eventDate = eventResponse.eventDate;
              },
              error: error => {
                CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
                console.error(error);
              },
            });
          },
          error: error => {
            CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
            console.error(error);
          },
        });
      }
    });
  }
}
