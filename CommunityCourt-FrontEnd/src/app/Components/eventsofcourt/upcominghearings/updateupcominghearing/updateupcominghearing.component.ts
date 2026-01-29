import { Component } from "@angular/core";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../Services/language.service";
import { CaseService } from "../../../../Services/case/case.service";
import { EventService } from "../../../../Services/event/event.service";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";

@Component({
  selector: "app-updateupcominghearing",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent],
  templateUrl: "./updateupcominghearing.component.html",
  styleUrl: "./updateupcominghearing.component.css",
})
export class UpdateupcominghearingComponent {
  sessionData: any = {};
  caseTitle: string = "";
  languageList: any[] = [];
  caseList: any[] = [];
  formSubmitted = false;
  existingDocumentUrl: string | null = null;
  documentUploadError: string | null = null;
  selectedDocumentFile: File | null = null;
  eventId: number = 0;
  eventTypeList: string[] = ["Conference", "International Conference"];
  selectedLanguageId: string | number | null = "";
  previewImageUrl: SafeResourceUrl | null = null;
  previewOldFileUrl: SafeResourceUrl | null = null;
  previewNewFileUrl: SafeResourceUrl | null = null;
  uploadError: string = "";
  constructor(
    private route: ActivatedRoute,
    private languageService: LanguageService,
    private caseService: CaseService,
    private eventService: EventService,
    private router: Router,
    private sanitizer: DomSanitizer,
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
    // this.fetchCases();
  }
  onLanguageChange(): void {
    const langId = this.sessionData.languageId;
    console.log("Selected Language ID:", langId);

    // Clear the case title dropdown completely
    this.caseList = [];
    this.sessionData.caseId = null;

    if (langId) {
      // Load new cases only if valid language is selected
      this.fetchCases({ LanguageId: langId });
    }
  }
  fetchCases(filters?: any): void {
    this.caseService.getAllCases(filters).subscribe({
      next: cases => {
        this.caseList = cases;
        console.log("Filtered cases loaded:", cases);
      },
      error: err => {
        console.error("Error loading cases:", err);
      },
    });
  }

  fetchSessionDataById(id: number): void {
    this.eventService.getEventById(id).subscribe(event => {
      this.sessionData = {
        title: event.title,
        languageId: event.languageId,
        eventDate: event.eventDate?.split("T")[0],
        caseId: event.case_Id,
        event_Type: event.event_Type,
      };
      if (event.fileUrl) {
        this.existingDocumentUrl = this.eventService.getPrivateFileUrl(event.fileUrl);
      }

      if (event.languageId) {
        this.fetchCases({ LanguageId: event.languageId });
      }

      if (event.case_Id) {
        this.caseService.getCaseById(event.case_Id).subscribe(caseData => {
          this.caseTitle = caseData.title;
        });
      }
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

      const fileReader = new FileReader();
      fileReader.onload = () => {
        const url = fileReader.result as string;
        this.previewNewFileUrl = this.sanitizer.bypassSecurityTrustResourceUrl(url);
      };
      fileReader.readAsDataURL(file);
    } else {
      this.documentUploadError = "File must be less than 10MB.";
      this.selectedDocumentFile = null;
      this.previewNewFileUrl = null;
    }
  }

  updateExternalSession(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid) return;

    const formData = new FormData();
    formData.append("Title", this.sessionData.title);
    formData.append("LanguageId", this.sessionData.languageId.toString());
    formData.append("EventDate", this.sessionData.eventDate);
    formData.append("Case_Id", this.sessionData.caseId.toString());
    formData.append("Event_Type", this.sessionData.event_Type);

    if (this.selectedDocumentFile) {
      formData.append("File", this.selectedDocumentFile, this.selectedDocumentFile.name);
    }

    this.eventService.updateEvent(this.eventId, formData).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "Event updated successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          this.previewOldFileUrl = this.previewNewFileUrl || this.previewOldFileUrl; // preserve preview
          this.previewNewFileUrl = null;
          this.selectedDocumentFile = null;
          form.resetForm();
          this.selectedDocumentFile = null;
          this.formSubmitted = false;
          this.router.navigate(["/admin/manage-events/upcominghearingdashboard"]);
        });
      },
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
