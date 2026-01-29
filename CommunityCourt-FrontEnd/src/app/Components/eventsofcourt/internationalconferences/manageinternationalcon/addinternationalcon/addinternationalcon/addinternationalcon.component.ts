import { Component } from "@angular/core";
import { BackButtonComponent } from "../../../../../../shared/back-button/back-button.component";
import Swal from "sweetalert2";
import { EventService } from "../../../../../../Services/event/event.service";
import { CaseService } from "../../../../../../Services/case/case.service";
import { LanguageService } from "../../../../../../Services/language.service";
import { Router, RouterModule } from "@angular/router";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";

@Component({
  selector: "app-addinternationalcon",
  standalone: true,
  imports: [BackButtonComponent, RouterModule, FormsModule, CommonModule],
  templateUrl: "./addinternationalcon.component.html",
  styleUrl: "./addinternationalcon.component.css",
})
export class addinternationalconComponent {
  selectedLanguageId: string | number | null = "";
  caseList: any[] = [];
  languageList: any[] = [];
  eventsdata: any[] = [];
  submitted = false;
  selectedFile: File | null = null;
  selectedCaseId: string | number | null = null;

  constructor(
    private eventService: EventService,
    private caseService: CaseService,
    private languageService: LanguageService,
    private router: Router,
  ) {}

  // onLanguageChange(): void {
  //   if (this.selectedLanguageId) {
  //     this.loadCases({ LanguageId: this.selectedLanguageId });
  //   } else {
  //     this.caseList = [];
  //   }
  // }

  onLanguageChange(): void {
    this.caseList = []; // Clear case list first
    this.selectedCaseId = null; // Reset selected case

    if (this.selectedLanguageId) {
      this.loadCases({ LanguageId: this.selectedLanguageId });
    }
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  ngOnInit(): void {
    this.loadLanguages();
    this.loadevents();
    this.loadCases();
  }

  loadLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: languages => {
        this.languageList = languages;
      },
      error: err => {
        console.error("Error loading languages:", err);
      },
    });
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
  loadevents(): void {
    this.eventService.getAllEventsByType("International Conference").subscribe({
      next: data => {
        this.eventsdata = data;
        console.log("events by type conference loaded", this.eventsdata);
      },
    });
  }

  onSubmit(form: NgForm): void {
    this.submitted = true;

    if (form.invalid) return;

    const formData = new FormData();
    formData.append("title", form.value.title);
    formData.append("Case_Id", this.selectedCaseId?.toString() || "");
    formData.append("languageId", form.value.languageId);
    formData.append("eventDate", form.value.eventDate);
    formData.append("Event_Type", "International Conference");
    if (this.selectedFile) {
      formData.append("file", this.selectedFile, this.selectedFile.name);
    }

    this.eventService.addEvent(formData).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "International Conference added successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          form.reset(); // Clear form after success
          window.history.back();
        });
      },
      error: err => {
        console.error("Error adding external court session:", err);

        if (err.status === 400 && err.error?.errors) {
          const validationMessages = Object.entries(err.error.errors)
            .map(([field, messages]) => `${field}: ${(messages as string[]).join(", ")}`)
            .join("\n");

          Swal.fire("Validation Error", validationMessages, "error");
        } else {
          Swal.fire("Error", "Failed to add external court session", "error");
        }
      },
    });
  }
}
