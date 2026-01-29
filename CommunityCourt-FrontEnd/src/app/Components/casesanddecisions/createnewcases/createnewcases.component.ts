import { Component, OnInit } from "@angular/core";
import { NgForm, FormsModule } from "@angular/forms";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { LanguageService } from "../../../Services/language.service";
import { CaseService } from "../../../Services/case/case.service";
import { Router } from "@angular/router";
import { CommonModule } from "@angular/common";
import Swal from "sweetalert2";
import { formatDate } from "@angular/common";
import { NgbDatepickerModule } from "@ng-bootstrap/ng-bootstrap";
import { NgbDateStruct } from "@ng-bootstrap/ng-bootstrap";
import { CustomDateParserFormatter } from "../custom-date-parser-formatter";
import { NgbDateParserFormatter } from "@ng-bootstrap/ng-bootstrap";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";
@Component({
  selector: "app-createnewcases",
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
  templateUrl: "./createnewcases.component.html",
  styleUrls: ["./createnewcases.component.css"],
})
export class CreatenewcasesComponent implements OnInit {
  submitted = false;
  languageList: any[] = [];
  filedDateModel: NgbDateStruct | null = null;
  decisionDateModel: NgbDateStruct | null = null;
  selectedFile: File | null = null;
  newCase = {
    content: "",
  };

  constructor(
    private caseService: CaseService,
    private languageService: LanguageService,
    private router: Router,
  ) {}

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe({
      next: data => {
        console.log("Languages loaded successfully:", data);
        this.languageList = data;
      },
      error: err => {
        console.error("Failed to load languages:", err);
      },
    });
  }
  updateContentFromEditor(html: string): void {
    this.newCase.content = html;
  }

  private pad(n: number): string {
    return n < 10 ? `0${n}` : `${n}`;
  }
  onSubmit(addForm: NgForm): void {
    this.submitted = true;

    if (addForm.invalid) {
      Swal.fire("Error", "Form is invalid", "error");
      return;
    }

    const formData = addForm.value;
    const today = formatDate(new Date(), "yyyy-MM-dd", "en-US");

    const formatNgbDate = (date: NgbDateStruct) =>
      `${date.year}-${this.pad(date.month)}-${this.pad(date.day)}`;

    // const payload = {
    //   title: formData.title,
    //   caseNumber: formData.caseNumber,
    //   suitNumber: formData.suitNumber,
    //   judicialNumber: formData.judicialNumber,
    // filedDate: formatNgbDate(this.filedDateModel!),
    //   decisionDate: formatNgbDate(this.decisionDateModel!),
    //   status: formData.status,
    //   natureOfCase: formData.natureOfCase,
    //   partiesInvolved: formData.partiesInvolved,
    //   judgeRapporteur: formData.judgeRapporteur,
    //   legalIssues: formData.legalIssues,
    //   country: formData.country,
    //   languageId: +formData.languageId,
    //   documentPath: formData.documentPath || "",
    //   // content: formData.content,
    //   content: this.newCase.content,

    //   createdAt: today,
    //   createdBy: 1,
    //   updatedAt: today,
    //   updatedBy: 1,
    //   isDeleted: false,
    // };
    const filedDate = this.filedDateModel ? formatNgbDate(this.filedDateModel) : "";

    const decisionDate = this.decisionDateModel ? formatNgbDate(this.decisionDateModel) : "";

    const formPayload = new FormData();
    formPayload.append("Title", formData.title);
    formPayload.append("CaseNumber", formData.caseNumber);
    formPayload.append("SuitNumber", formData.suitNumber);
    formPayload.append("JudicialNumber", formData.judicialNumber);
    formPayload.append("FiledDate", filedDate);
    formPayload.append("DecisionNumber", formData.decisionNumber);
    formPayload.append("TypeofDecision", formData.typeofDecision);
    formPayload.append("DecisionDate", decisionDate);
    formPayload.append("Status", formData.status);
    formPayload.append("NatureOfCase", formData.natureOfCase);
    formPayload.append("PartiesInvolved", formData.partiesInvolved);
    formPayload.append("JudgeRapporteur", formData.judgeRapporteur);
    formPayload.append("LegalIssues", formData.legalIssues);
    formPayload.append("Country", formData.country);
    formPayload.append("LanguageId", formData.languageId.toString());
    formPayload.append("Content", this.newCase.content);
    formPayload.append("CreatedAt", today);
    formPayload.append("CreatedBy", "1");
    formPayload.append("UpdatedAt", today);
    formPayload.append("UpdatedBy", "1");
    formPayload.append("IsDeleted", "false");
    if (this.selectedFile) {
      formPayload.append("Document", this.selectedFile);
    }
    // const requestBody = { caseDto: payload };

    this.caseService.createCase(formPayload).subscribe({
      next: response => {
        Swal.fire({
          title: "Success",
          text: "Case created successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          addForm.reset();
          this.router.navigate(["/admin/search-cases"]);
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
