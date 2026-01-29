import { Component, OnInit } from "@angular/core";
import { CaseService } from "../../../Services/case/case.service";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { ActivatedRoute, Router } from "@angular/router";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { Location } from "@angular/common";
import Swal from "sweetalert2"; // For alert messages
import { LanguageService } from "../../../Services/language.service"; // Import the LanguageService
import { NgbDateStruct } from "@ng-bootstrap/ng-bootstrap";
import { NgbDatepickerModule } from "@ng-bootstrap/ng-bootstrap";
import { NgbDateParserFormatter } from "@ng-bootstrap/ng-bootstrap";
import { CustomDateParserFormatter } from "../custom-date-parser-formatter";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";
import { APP_CONSTANTS } from "../../../constants";
@Component({
  selector: "app-editcases",
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    BackButtonComponent,
    NgbDatepickerModule,
    TextEditorComponent,
  ],
  providers: [{ provide: NgbDateParserFormatter, useClass: CustomDateParserFormatter }],
  templateUrl: "./editcases.component.html",
  styleUrls: ["./editcases.component.css"],
})
export class EditCasesComponent implements OnInit {
  caseData: any = {}; // Directly store the case details here
  filedDateStruct: NgbDateStruct | null = null; // For ng-bootstrap datepicker
  decisionDateStruct: NgbDateStruct | null = null;
  id: number = 0; // This should be a number, not a string
  formSubmitted: boolean = false; // Flag to handle form submission
  selectedFile: File | null = null;
  existingDocumentUrl: string | null = null;

  languageList: any[] = [];
  newCase = {
    content: "",
  };

  constructor(
    private caseService: CaseService,
    private route: ActivatedRoute,
    private router: Router,
    private location: Location,
    private languageService: LanguageService, // Inject the LanguageService
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      console.log(params["id"]); // Log the id from query params
      this.id = +params["id"]; // Convert to a number
      if (this.id) {
        this.getCaseById(this.id);
      }
      this.getLanguages(); // Fetch languages when the component initializes
    });
  }
  onFileSelected(event: any): void {
    // const file = event.target.files[0];
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }
  updateContentFromEditor(html: string): void {
    this.newCase.content = html;
  }

  getLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: (languages: any[]) => {
        this.languageList = languages;
        console.log("Languages loaded:", this.languageList);
      },
      error: err => {
        console.error("Error fetching languages", err);
      },
    });
  }

  getCaseById(id: number): void {
    this.caseService.getCaseById(id).subscribe({
      next: (response: any) => {
        this.caseData = response;
        console.log("Case Data:", this.caseData);
        if (this.caseData.filedDate) {
          const date = new Date(this.caseData.filedDate);
          this.filedDateStruct = {
            year: date.getFullYear(),
            month: date.getMonth() + 1,
            day: date.getDate(),
          };
        }
        if (this.caseData.decisionDate) {
          const date = new Date(this.caseData.decisionDate);
          this.decisionDateStruct = {
            year: date.getFullYear(),
            month: date.getMonth() + 1,
            day: date.getDate(),
          };
        }
        this.newCase.content = this.caseData.content || "";
        // 👇 If the document path is returned (adjust the property name as needed)
        if (this.caseData.documentPath) {
          this.existingDocumentUrl = `${APP_CONSTANTS.apiBaseUrl}/${this.caseData.documentPath}`;
        }
      },
      error: error => {
        Swal.fire("Error", "Case data not found", "error");
        console.error(error);
      },
    });
  }

  formatDateOnly(value: string | Date | null): string | null {
    if (!value) return null;
    const date = new Date(value);
    return date.toISOString().split("T")[0]; // 'yyyy-MM-dd'
  }

  // Update case details
  updateCase(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid) {
      Swal.fire("Error", "Form is invalid", "error");
      return;
    }
    console.log("Submitting full case payload:", this.caseData);
    this.caseData.content = this.newCase.content;
    console.log("Submitting case with ID:", this.id); // Debugging line
    if (this.filedDateStruct) {
      this.caseData.filedDate = this.formatDateOnly(
        new Date(
          this.filedDateStruct.year,
          this.filedDateStruct.month - 1,
          this.filedDateStruct.day,
        ),
      );
    }
    if (this.decisionDateStruct) {
      this.caseData.decisionDate = this.formatDateOnly(
        new Date(
          this.decisionDateStruct.year,
          this.decisionDateStruct.month - 1,
          this.decisionDateStruct.day,
        ),
      );
    }
    // Constructing the payload to send to the backend
    // const payload = {
    //   // caseDto: { ...this.caseData, updatedAt: this.formatDateOnly(new Date()) },
    //   ...this.caseData,
    //   updatedAt: this.formatDateOnly(new Date()),
    // };

    const formData = new FormData();

    formData.append("id", this.caseData.id); // optional if your CaseDto expects it
    formData.append("title", this.caseData.title);
    formData.append("languageId", this.caseData.languageId);
    formData.append("caseNumber", this.caseData.caseNumber);
    formData.append("filedDate", this.caseData.filedDate);
    formData.append("judicialNumber", this.caseData.judicialNumber);
    formData.append("natureOfCase", this.caseData.natureOfCase);
    formData.append("status", this.caseData.status);
    formData.append("judgeRapporteur", this.caseData.judgeRapporteur);
    formData.append("content", this.caseData.content);
    formData.append("createdBy", this.caseData.createdBy);
    formData.append("updatedAt", this.formatDateOnly(new Date()) || "");
    formData.append("decisionnumber", this.caseData.decisionNumber);
    formData.append("typeofDecision", this.caseData.typeofDecision);
    formData.append("decisionDate", this.caseData.decisionDate || "");
    formData.append("country", this.caseData.country || "");
    formData.append("legalIssues", this.caseData.legalIssues || "");
    formData.append("suitNumber", this.caseData.suitNumber || "");
    formData.append("partiesInvolved", this.caseData.partiesInvolved || "");
    formData.append("createdAt", this.caseData.createdAt || "");
    formData.append("documentPath", this.caseData.documentPath || "");

    if (this.selectedFile) {
      formData.append("document", this.selectedFile);
    }

    const caseId = this.caseData.id;
    if (caseId == null) {
      Swal.fire("Error", "Cannot update case: Missing ID", "error");
      return;
    }

    // Call the updateCase service method and pass the caseId and payload
    this.caseService.updateCase(caseId, formData).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "Case updated successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          form.reset();
          this.router.navigate(["/admin/search-cases"]); // Redirect to case list after update
        });
      },
      error: error => {
        console.error("Full error object:", error);

        if (error.status === 400 && error.error?.errors) {
          const validationMessages = Object.entries(error.error.errors)
            .map(([field, messages]) => `${field}: ${(messages as string[]).join(", ")}`)
            .join("\n");

          Swal.fire("Validation Error", validationMessages, "error");
        } else {
          Swal.fire("Error", "Case update failed", "error");
        }
      },
    });
  }

  // Go back to the previous page
  goBack(): void {
    this.location.back();
  }
}
