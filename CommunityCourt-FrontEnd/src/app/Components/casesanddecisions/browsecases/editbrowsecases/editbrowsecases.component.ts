import { Component, OnInit } from "@angular/core";
import { CaseService } from "../../../../Services/case/case.service";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { ActivatedRoute, Router } from "@angular/router";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { Location } from "@angular/common";
import Swal from "sweetalert2"; // For alert messages
import { LanguageService } from "../../../../Services/language.service"; // Import the LanguageService
import { NgbDateStruct } from "@ng-bootstrap/ng-bootstrap";
import { NgbDatepickerModule } from "@ng-bootstrap/ng-bootstrap";
import { NgbDateParserFormatter } from "@ng-bootstrap/ng-bootstrap";
import { CustomDateParserFormatter } from "../../custom-date-parser-formatter";
import { NewsService } from "../../../../Services/newsandupdates/news.service";
import { APP_CONSTANTS } from "../../../../constants";
import { BrowseCaseService } from "../../../../Services/browsecases/browse-case.service";

@Component({
  selector: "app-editbrowsecases",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent, NgbDatepickerModule],
  providers: [{ provide: NgbDateParserFormatter, useClass: CustomDateParserFormatter }],
  templateUrl: "./editbrowsecases.component.html",
  styleUrl: "./editbrowsecases.component.css",
})
export class EditbrowsecasesComponent {
  caseData: any = {}; // Directly store the case details here
  // filedDateStruct: NgbDateStruct | null = null; // For ng-bootstrap datepicker
  maintenanceStartDateStruct: NgbDateStruct | null = null;
  maintenanceEndDateStruct: NgbDateStruct | null = null;

  id: number = 0; // This should be a number, not a string
  formSubmitted: boolean = false; // Flag to handle form submission

  languageList: any[] = [];

  constructor(
    private newsService: NewsService,
    private caseService: CaseService,
    private route: ActivatedRoute,
    private router: Router,
    private location: Location,
    private languageService: LanguageService, // Inject the LanguageService
    private browsecaseservice: BrowseCaseService, // Inject the BrowseCaseService
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      console.log(params["id"]); // Log the id from query params
      this.id = +params["id"]; // Convert to a number
      if (this.id) {
        this.getbrowsecaseById(this.id);
      }
      this.getLanguages(); // Fetch languages when the component initializes
    });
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

  getbrowsecaseById(id: number): void {
    this.browsecaseservice.getBrowseCaseById(id).subscribe({
      next: (response: any) => {
        console.log("browsecase data received:", response);
        this.caseData = response;
        console.log("browsecase Data:", this.caseData);
      },
      error: error => {
        Swal.fire("Error", "Case data not found", "error");
        console.error(error);
      },
    });
  }

  // Update case details
  updatebrowsecase(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid) {
      Swal.fire("Error", "Form is invalid", "error");
      return;
    }
    console.log("Submitting full case payload:", this.caseData);

    console.log("Submitting News with ID:", this.id); // Debugging line

    // Constructing the payload to send to the backend
    const payload = {
      ...this.caseData,
    };

    const newsId = this.caseData.id;
    if (newsId == null) {
      Swal.fire("Error", "Cannot update case: Missing ID", "error");
      return;
    }

    // Call the updateCase service method and pass the caseId and payload
    this.browsecaseservice.updateBrowseCase({ browseCaseDto: this.caseData }).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "Case updated successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          form.reset();
          this.router.navigate(["/admin/view-browse-cases"]);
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
          Swal.fire("Error", "Browse Case update failed", "error");
        }
      },
    });
  }

  // Go back to the previous page
  goBack(): void {
    this.location.back();
  }
}
