import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { FormsModule, NgForm } from "@angular/forms";
import { RouterModule, ActivatedRoute } from "@angular/router";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { CaseService } from "../../../../../Services/case/case.service";
import { EventService } from "../../../../../Services/event/event.service";
import { LanguageService } from "../../../../../Services/language.service";
import Swal from "sweetalert2";
import { Router } from "@angular/router";
@Component({
  selector: "app-editexternalcourtsessions",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent],
  templateUrl: "./editexternalcourtsessions.component.html",
  styleUrl: "./editexternalcourtsessions.component.css",
})
export class EditexternalcourtsessionsComponent implements OnInit {
  sessionData: any = {};
  caseTitle: string = "";
  languageList: any[] = [];
  caseList: any[] = [];
  formSubmitted = false;
  existingDocumentUrl: string | null = null;
  documentUploadError: string | null = null;
  selectedDocumentFile: File | null = null;
  eventId: number = 0;

  constructor(
    private route: ActivatedRoute,
    private languageService: LanguageService,
    private caseService: CaseService,
    private eventService: EventService,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {
      this.eventId = Number(params.get("id"));
      console.log("Extracted eventId from URL:", this.eventId);

      if (this.eventId) {
        this.fetchSessionDataById(this.eventId);
      }
    });

    this.fetchLanguages();
    this.fetchCases();
  }
  onLanguageChange(): void {
    if (this.sessionData.languageId) {
      this.fetchCases({ LanguageId: this.sessionData.languageId });
    } else {
      this.caseList = [];
    }
  }
  // fetchCases(): void {
  //   this.caseService.getAllCases().subscribe(cases => {
  //     this.caseList = cases;
  //   });
  // }
  fetchCases(filters?: any): void {
    this.caseService.getAllCases(filters).subscribe(cases => {
      this.caseList = cases;
    });
  }

  fetchSessionDataById(id: number): void {
    this.eventService.getEventById(id).subscribe(event => {
      this.sessionData = {
        title: event.title,
        languageId: event.languageId,
        eventDate: event.eventDate?.split("T")[0],
        caseId: event.case_Id,
      };
      if (event.fileUrl) {
        this.existingDocumentUrl = this.eventService.getPrivateFileUrl(event.fileUrl);
      }

      if (event.case_Id) {
        this.caseService.getCaseById(event.case_Id).subscribe(caseData => {
          this.caseTitle = caseData.title;
        });
      }
      this.fetchCases({ LanguageId: this.sessionData.languageId });
      console.log("session mapped data", this.sessionData);
      console.log("file url", event.fileUrl);
    });
  }

  fetchLanguages(): void {
    this.languageService.getLanguages().subscribe(languages => {
      this.languageList = languages;
    });
  }

  onDocumentSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (file && file.size <= 10 * 1024 * 1024) {
      this.selectedDocumentFile = file;
      this.documentUploadError = null;
    } else {
      this.documentUploadError = "File must be less than 10MB.";
      this.selectedDocumentFile = null;
    }
  }

  updateExternalSession(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid) return;

    const formData = new FormData();
    formData.append("Title", this.sessionData.title);
    formData.append("LanguageId", this.sessionData.languageId.toString());
    formData.append("EventDate", this.sessionData.eventDate);
    // Note Case_Id matches backend property name exactly
    formData.append("Case_Id", this.sessionData.caseId.toString());
    formData.append("Event_Type", "Conference");

    if (this.selectedDocumentFile) {
      formData.append("File", this.selectedDocumentFile, this.selectedDocumentFile.name);
    }

    this.eventService.updateEvent(this.eventId, formData).subscribe({
      // next: () => {
      //   alert("Event updated successfully!");
      // },

      next: () => {
        Swal.fire({
          title: "Success",
          text: "Event updated successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          form.resetForm();
          this.selectedDocumentFile = null;
          this.formSubmitted = false;
          this.router.navigate(["/admin/viewexternalcourtsessions"]);
        });
      },
      // error: err => {
      //   console.error("Update failed:", err);
      // },
      error: error => {
        console.error("Update failed:", error);

        if (error.status === 400 && error.error?.errors) {
          const validationMessages = Object.entries(error.error.errors)
            .map(([field, messages]) => `${field}: ${(messages as string[]).join(", ")}`)
            .join("\n");

          Swal.fire("Validation Error", validationMessages, "error");
        } else {
          Swal.fire("Error", "Event update failed", "error");
        }
      },
    });
  }
}
