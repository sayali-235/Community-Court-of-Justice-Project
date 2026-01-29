import { Component, OnInit } from "@angular/core";
import { NgForm, FormsModule } from "@angular/forms";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { LanguageService } from "../../../../Services/language.service";
import { CaseService } from "../../../../Services/case/case.service";
import { Router } from "@angular/router";
import { CommonModule } from "@angular/common";
import Swal from "sweetalert2";
import { NgbDatepickerModule } from "@ng-bootstrap/ng-bootstrap";
import { NgbDateStruct } from "@ng-bootstrap/ng-bootstrap";
import { CustomDateParserFormatter } from "../../custom-date-parser-formatter";
import { NgbDateParserFormatter } from "@ng-bootstrap/ng-bootstrap";
import { NewsService } from "../../../../Services/newsandupdates/news.service";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";
import { MatTooltip } from "@angular/material/tooltip";
@Component({
  selector: "app-addmaintenancealert",
  standalone: true,
  imports: [
    BackButtonComponent,
    FormsModule,
    CommonModule,
    NgbDatepickerModule,
    TextEditorComponent,
  ],
  providers: [
    {
      provide: NgbDateParserFormatter,
      useClass: CustomDateParserFormatter,
    },
  ],
  templateUrl: "./addmaintenancealert.component.html",
  styleUrl: "./addmaintenancealert.component.css",
})
export class AddmaintenancealertComponent implements OnInit {
  submitted = false;
  languageList: any[] = [];
  filedDateModel: NgbDateStruct | null = null;
  decisionDateModel: NgbDateStruct | null = null;
  newsList: any[] = [];
  uploadedFilePath: string = "";
  imageUploadError: string = "";
  selectedFile: File | null = null;
  newCase = {
    content: "",
  };

  // Changed these from string to NgbDateStruct | null
  maintenanceAlertStartDateModel: NgbDateStruct | null = null;
  maintenanceAlertEndDateModel: NgbDateStruct | null = null;

  constructor(
    private newsService: NewsService,
    private caseService: CaseService,
    private languageService: LanguageService,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe({
      next: data => {
        this.languageList = data;
      },
      error: err => {
        console.error("Failed to load languages:", err);
      },
    });

    this.newsService.getNewsByType("mainteance_alert").subscribe({
      next: data => {
        this.newsList = data;
      },
      error: error => {
        console.error("Failed to load news:", error);
      },
    });
  }
  updateContentFromEditor(html: string): void {
    this.newCase.content = html;
  }

  private pad(n: number): string {
    return n < 10 ? `0${n}` : `${n}`;
  }

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
      this.imageUploadError = "";
    } else {
      this.selectedFile = null;
      this.imageUploadError = "Please select a valid image file.";
    }
  }

  // Convert NgbDateStruct to ISO string (UTC midnight)
  convertNgbDateToISOString(date: NgbDateStruct | null): string {
    if (!date) return "";
    const year = date.year;
    const month = this.pad(date.month);
    const day = this.pad(date.day);

    // Construct date string yyyy-MM-dd and create Date object
    // Using UTC midnight to avoid timezone issues
    const isoString = new Date(Date.UTC(year, date.month - 1, date.day)).toISOString();

    return isoString;
  }

  onSubmit(addForm: NgForm): void {
    this.submitted = true;

    if (addForm.invalid) {
      Swal.fire("Error", "Form is invalid", "error");
      return;
    }

    const today = new Date().toISOString().split("T")[0];

    const formPayload = new FormData();

    formPayload.append("Title", addForm.value.title);
    // formPayload.append("Content", addForm.value.content);
    formPayload.append("Content", this.newCase.content);
    formPayload.append("Type", "maintenance_alert");
    formPayload.append("LanguageId", addForm.value.languageId.toString());
    // formPayload.append("CreatedAt", today);
    // formPayload.append("CreatedBy", "1");
    // formPayload.append("UpdatedAt", today);
    // formPayload.append("UpdatedBy", "1");
    formPayload.append("FileType", "Img");
    formPayload.append("FilePath", this.uploadedFilePath || "");

    // Convert NgbDateStruct to ISO strings for maintenance alert dates
    const startDateISO = this.convertNgbDateToISOString(this.maintenanceAlertStartDateModel);
    const endDateISO = this.convertNgbDateToISOString(this.maintenanceAlertEndDateModel);

    formPayload.append("MaintenanceAlertStartDate", startDateISO);
    formPayload.append("MaintenanceAlertEndDate", endDateISO);

    if (this.selectedFile) {
      formPayload.append("File", this.selectedFile);
    }

    this.newsService.createNews(formPayload).subscribe({
      next: response => {
        Swal.fire({
          title: "Success",
          text: "Maintenance Alert created successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          addForm.resetForm();
          this.router.navigate(["/admin/view-maintenance-alert"]);
        });
      },
      error: error => {
        console.error("Error creating case:", error);
        if (error.status === 400 && error.error?.errors) {
          const validationMessages = Object.entries(error.error.errors)
            .map(([field, messages]) => `${field}: ${(messages as string[]).join(", ")}`)
            .join("\n");
          Swal.fire("Validation Error", validationMessages, "error");
        } else {
          Swal.fire("Error", "Failed to create the case", "error");
        }
      },
    });
  }
}
