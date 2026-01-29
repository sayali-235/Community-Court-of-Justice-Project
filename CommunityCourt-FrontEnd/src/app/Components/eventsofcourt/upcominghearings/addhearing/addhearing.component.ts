import { Component } from "@angular/core";
import { Events } from "../../../../Model/event/events.model";
import { EventService } from "../../../../Services/event/event.service";
import { CaseService } from "../../../../Services/case/case.service";
import { LanguageService } from "../../../../Services/language.service";
import { Router, RouterModule } from "@angular/router";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { APP_CONSTANTS } from "../../../../constants";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";

@Component({
  selector: "app-addhearing",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent],
  templateUrl: "./addhearing.component.html",
  styleUrl: "./addhearing.component.css",
})
export class AddhearingComponent {
  caseList: any[] = [];
  languageList: any[] = [];
  submitted = false;
  previewImageUrl: string | null = null;
  selectedFile: File | null = null;
  uploadedFileName: string = "";
  imageError: string = "";
  previewUrl: SafeResourceUrl | null = null;
  selectedLanguageId: string | number | null = "";
  selectedCaseId: string | number | null = null;

  constructor(
    private eventService: EventService,
    private caseService: CaseService,
    private languageService: LanguageService,
    private router: Router,
    private sanitizer: DomSanitizer,
  ) {}

  ngOnInit(): void {
    this.loadLanguages();
    this.loadCases();
  }

  loadLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: res => (this.languageList = res),
      error: err => console.error("Error loading languages:", err),
    });
  }
  onLanguageChange(): void {
    this.caseList = []; // Clear case list first
    this.selectedCaseId = null; // Reset selected case

    if (this.selectedLanguageId) {
      this.loadCases({ LanguageId: this.selectedLanguageId });
    }
  }

  loadCases(filters?: any): void {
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
  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) {
      this.imageError = "Please select a file.";
      return;
    }

    if (file.type !== "application/pdf") {
      this.imageError = "Only PDF files are allowed.";
      this.selectedFile = null;
      this.uploadedFileName = "";
      this.previewImageUrl = null;
      this.previewUrl = null;
      return;
    }

    this.imageError = "";
    this.selectedFile = file;

    const formData = new FormData();
    formData.append("file", file);

    this.eventService.uploadImage(formData).subscribe({
      next: res => {
        this.uploadedFileName = res.fileName;
        const fullPath = this.getFullFilePath();
        this.previewUrl = this.sanitizer.bypassSecurityTrustResourceUrl(fullPath);
        this.previewImageUrl = fullPath;
      },
      error: err => {
        console.error("File upload failed:", err);
        this.imageError = "Failed to upload file.";
      },
    });
  }

  getFullFilePath(): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${this.uploadedFileName}`;
  }

  onSubmit(form: NgForm): void {
    this.submitted = true;
    if (form.invalid) return;

    const formData = new FormData();
    formData.append("title", form.value.title);
    formData.append("Case_Id", form.value.caseId);
    formData.append("languageId", form.value.languageId);
    formData.append("eventDate", form.value.eventDate);
    formData.append("Event_Type", form.value.event_Type);

    if (this.selectedFile) {
      formData.append("file", this.selectedFile, this.selectedFile.name);
    }

    this.eventService.addEvent(formData).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "Event added successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          form.resetForm();
          this.router.navigate(["admin/manage-events/upcominghearingdashboard"]);
        });
      },
      error: err => {
        console.error("Error adding event:", err);
        if (err.status === 400 && err.error?.errors) {
          const validationMessages = Object.entries(err.error.errors)
            .map(([field, messages]) => `${field}: ${(messages as string[]).join(", ")}`)
            .join("\n");
          Swal.fire("Validation Error", validationMessages, "error");
        } else {
          Swal.fire("Error", "Failed to add event.", "error");
        }
      },
    });
  }

  goBack(): void {
    this.router.navigate(["/admin/manage-structure/structureofcourtdashboard"]);
  }
  getSanitizedFilePath(): SafeResourceUrl {
    return this.sanitizer.bypassSecurityTrustResourceUrl(this.getFullFilePath());
  }
}
