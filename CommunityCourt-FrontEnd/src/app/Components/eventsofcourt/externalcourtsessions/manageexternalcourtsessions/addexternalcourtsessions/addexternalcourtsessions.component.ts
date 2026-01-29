import { Component, OnInit } from "@angular/core";
import { NgForm } from "@angular/forms";
import { EventService } from "../../../../../Services/event/event.service";
import { LanguageService } from "../../../../../Services/language.service";
import { CaseService } from "../../../../../Services/case/case.service";
import { Router } from "@angular/router";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import Swal from "sweetalert2";

@Component({
  selector: "app-addexternalcourtsessions",
  standalone: true,
  imports: [BackButtonComponent, CommonModule, FormsModule],
  templateUrl: "./addexternalcourtsessions.component.html",
  styleUrl: "./addexternalcourtsessions.component.css",
})
export class AddexternalcourtsessionsComponent implements OnInit {
  // selectedLanguageId: number | null = null;
  selectedLanguageId: string | number | null = "";

  caseList: any[] = [];
  languageList: any[] = [];
  eventsdata: any[] = [];
  submitted = false;
  selectedFile: File | null = null;
  constructor(
    private eventService: EventService,
    private caseService: CaseService,
    private languageService: LanguageService,
    private router: Router,
  ) {}

  onLanguageChange(): void {
    if (this.selectedLanguageId) {
      this.loadCases({ LanguageId: this.selectedLanguageId });
    } else {
      this.caseList = [];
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
  // loadCases(): void {
  //   this.caseService.getAllCases().subscribe({
  //     next: cases => {
  //       this.caseList = cases;
  //       console.log("loaded cases", cases);
  //     },
  //     error: err => {
  //       console.error("Error loading cases:", err);
  //     },
  //   });
  // }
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
    this.eventService.getAllEventsByType("Conference").subscribe({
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
    formData.append("Case_Id", form.value.caseId);
    formData.append("languageId", form.value.languageId);
    formData.append("eventDate", form.value.eventDate);
    formData.append("Event_Type", "Conference");
    if (this.selectedFile) {
      formData.append("file", this.selectedFile, this.selectedFile.name);
    }

    this.eventService.addEvent(formData).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "External court session added successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          form.reset(); // Clear form after success
          this.router.navigate(["admin/viewexternalcourtsessions"]);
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
