import { Component, OnInit } from "@angular/core";
import { NgForm, FormsModule } from "@angular/forms";
import { CommonModule, Location } from "@angular/common";
import { ActivatedRoute, Router } from "@angular/router";
import Swal from "sweetalert2";
import {
  NgbDateStruct,
  NgbDatepickerModule,
  NgbDateParserFormatter,
} from "@ng-bootstrap/ng-bootstrap";
import { CustomDateParserFormatter } from "../../custom-date-parser-formatter";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { LanguageService } from "../../../../Services/language.service";
import { NewsService } from "../../../../Services/newsandupdates/news.service";
import { APP_CONSTANTS } from "../../../../constants";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";
@Component({
  selector: "app-editmaintenancealert",
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    BackButtonComponent,
    NgbDatepickerModule,
    TextEditorComponent,
  ],
  providers: [{ provide: NgbDateParserFormatter, useClass: CustomDateParserFormatter }],
  templateUrl: "./editmaintenancealert.component.html",
  styleUrl: "./editmaintenancealert.component.css",
})
export class EditmaintenancealertComponent {
  submitted = false;
  newsdataData: any = {};
  maintenanceStartDateStruct: NgbDateStruct | null = null;
  maintenanceEndDateStruct: NgbDateStruct | null = null;

  imageUploadError = "";
  selectedFile: File | null = null;
  previewUrl: string | null = null;

  id = 0;
  formSubmitted = false;
  languageList: any[] = [];
  newCase = {
    content: "",
  };

  constructor(
    private newsService: NewsService,
    private route: ActivatedRoute,
    private router: Router,
    private location: Location,
    private languageService: LanguageService,
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.id = +params["id"];
      if (this.id) this.getNewsById(this.id);
      this.getLanguages();
    });
  }

  getLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: langs => (this.languageList = langs),
      error: err => console.error("Error fetching languages", err),
    });
  }
  updateContentFromEditor(html: string): void {
    this.newCase.content = html;
  }

  getNewsById(id: number): void {
    this.newsService.getNewsById(id).subscribe({
      next: resp => {
        this.newsdataData = resp;
        console.log("News data:", this.newsdataData);
        if (resp.filePath) this.loadImagePreview(resp.filePath);
        if (resp.maintenanceAlertStartDate) {
          const d = new Date(resp.maintenanceAlertStartDate);
          this.maintenanceStartDateStruct = {
            year: d.getFullYear(),
            month: d.getMonth() + 1,
            day: d.getDate(),
          };
        }
        if (resp.maintenanceAlertEndDate) {
          const d = new Date(resp.maintenanceAlertEndDate);
          this.maintenanceEndDateStruct = {
            year: d.getFullYear(),
            month: d.getMonth() + 1,
            day: d.getDate(),
          };
        }
        this.newCase.content = this.newsdataData.content || "";
      },
      error: () => Swal.fire("Error", "Maintenance ALert not found", "error"),
    });
  }

  loadImagePreview(filePath: string): void {
    const base = APP_CONSTANTS.apiBaseUrl.replace(/\/+$/, "");
    const path = filePath.replace(/^\/+/, "");
    this.previewUrl = `${base}/${path}`;
  }

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) {
      this.selectedFile = input.files[0];
      this.imageUploadError = "";
      const reader = new FileReader();
      reader.onload = () => (this.previewUrl = reader.result as string);
      reader.readAsDataURL(this.selectedFile);
    } else {
      this.selectedFile = null;
      this.previewUrl = null;
      this.imageUploadError = "Please select a valid image file.";
    }
  }

  formatDateOnly(value: string | Date | null): string | null {
    if (!value) return null;
    return new Date(value).toISOString().split("T")[0];
  }

  createUTCDateOnly(d: NgbDateStruct): string {
    return new Date(Date.UTC(d.year, d.month - 1, d.day)).toISOString().split("T")[0];
  }

  updatePressrelease(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid) {
      Swal.fire("Error", "Form is invalid", "error");
      return;
    }
    this.newsdataData.content = this.newCase.content;
    // convert ngbDateStructs to ISO dates
    if (this.maintenanceStartDateStruct) {
      this.newsdataData.maintenanceAlertStartDate = this.createUTCDateOnly(
        this.maintenanceStartDateStruct,
      );
    }
    if (this.maintenanceEndDateStruct) {
      this.newsdataData.maintenanceAlertEndDate = this.createUTCDateOnly(
        this.maintenanceEndDateStruct,
      );
    }

    const newsId = this.newsdataData.id;
    if (!newsId) {
      Swal.fire("Error", "Cannot update: Missing ID", "error");
      return;
    }

    // --- build multipart/form-data ---
    const formData = new FormData();
    // append all scalar fields
    Object.entries(this.newsdataData).forEach(([key, value]) => {
      if (value != null && key !== "selectedFile") {
        formData.append(key, String(value));
      }
    });
    // append the new file
    if (this.selectedFile) {
      formData.append("File", this.selectedFile, this.selectedFile.name);
    }

    // call the service
    this.newsService.updateNews(newsId, formData).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "Updated!",
          icon: "success",
          timer: 2000,
          showConfirmButton: false,
        }).then(() => {
          form.reset();
          this.router.navigate(["/admin/view-maintenance-alert"]);
        });
      },
      error: err => {
        console.error("Update error:", err);
        Swal.fire("Error", "Update failed", "error");
      },
    });
  }

  goBack(): void {
    this.location.back();
  }
}
