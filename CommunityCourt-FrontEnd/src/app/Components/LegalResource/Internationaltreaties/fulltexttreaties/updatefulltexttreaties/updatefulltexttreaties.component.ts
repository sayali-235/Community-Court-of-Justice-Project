import { Component } from "@angular/core";
import { Legalresource } from "../../../../../Model/Legalresource/legalresource";
import { Language } from "../../../../../Model/language";
import { APP_CONSTANTS } from "../../../../../constants";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LegalResourceService } from "../../../../../Services/Legalresource/legal-resource.service";
import { LanguageService } from "../../../../../Services/language.service";
import Swal from "sweetalert2";
import { NgForm, FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../../shared/text-editor/text-editor.component";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";

@Component({
  selector: "app-updatefulltexttreaties",
  standalone: true,
  imports: [FormsModule, CommonModule, RouterModule, BackButtonComponent, TextEditorComponent], // Add other required components like TextEditor if used
  templateUrl: "./updatefulltexttreaties.component.html",
  styleUrls: ["./updatefulltexttreaties.component.css"],
})
export class UpdatefulltexttreatiesComponent {
  updateContent: Legalresource | null = null;

  languageList: Language[] = [];
  uploadError: string = "";
  previewImageUrl: SafeResourceUrl | null = null;
  previewOldFileUrl: SafeResourceUrl | null = null;
  previewNewFileUrl: SafeResourceUrl | null = null;
  formSubmitted = false;
  baseUrl = APP_CONSTANTS.apiBaseUrl;

  constructor(
    private route: ActivatedRoute,
    private legalService: LegalResourceService,
    private router: Router,
    private languageService: LanguageService,
    private sanitizer: DomSanitizer,
  ) {}

  ngOnInit(): void {
    const legalResourceId = this.route.snapshot.queryParamMap.get("legalResourceId");
    if (legalResourceId) {
      this.loadLegalResourceById(parseInt(legalResourceId));
    }

    this.getAllLanguages();
  }

  loadLegalResourceById(legalResourceId: number): void {
    this.legalService.getLegalResourceById(legalResourceId).subscribe({
      next: data => {
        this.updateContent = { ...data, legalResourceId: legalResourceId };
        if (data.fileUrl) {
          this.previewOldFileUrl = this.getSanitizedFileUrl(data.fileUrl);
          console.log("Image path from API:", data.fileUrl);
        }
      },
      error: err => {
        console.error("Error loading content:", err);
        Swal.fire("Error", "Could not load content.", "error");
      },
    });
  }

  getAllLanguages(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  updateFullText(form: NgForm): void {
    this.formSubmitted = true;

    if (form.invalid || !this.updateContent) return;

    this.legalService.updateLegalResource(this.updateContent).subscribe(
      res => {
        Swal.fire({
          title: "Success",
          text: "Full-Text Treaties Updated Successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        }).then(() => {
          form.reset();
          this.router.navigate([
            "/admin/manage-legalresource/internationaltreaties/fulltexttreatiesdashboard",
          ]);
        });
      },
      error => {
        Swal.fire({
          title: "Error",
          text: "Failed to Update Full-Text Treaties",
          icon: "error",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        });
      },
    );
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) {
      this.uploadError = "Please select a file.";
      return;
    }

    if (file.type !== "application/pdf") {
      this.uploadError = "Only PDF files are allowed.";
      return;
    }

    const oldFileName = this.updateContent?.fileUrl
      ? this.updateContent.fileUrl.split("/").pop()
      : null;

    const formData = new FormData();
    formData.append("file", file);

    if (!oldFileName) {
      this.legalService.uploadFile(formData).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.fileUrl = res.fileName;
          }
          this.previewImageUrl = this.getSanitizedFileUrl(res.fileName);
          this.uploadError = "";
        },
        error: err => {
          console.error("Upload failed:", err);
          this.uploadError = "File upload failed. Try again.";
        },
      });
    } else {
      this.legalService.updateImage(file, oldFileName).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.fileUrl = res.fileName;
          }
          this.previewNewFileUrl = this.getSanitizedFileUrl(res.fileName);
          this.uploadError = "";
        },
        error: err => {
          console.error("File update failed:", err);
          this.uploadError = "File upload failed. Try again.";
        },
      });
    }
  }

  getSanitizedFileUrl(filePath?: string): SafeResourceUrl | null {
    const fullUrl = filePath ? `${this.baseUrl}/${filePath}` : "";
    return fullUrl ? this.sanitizer.bypassSecurityTrustResourceUrl(fullUrl) : null;
  }
  updateContentFromEditor(html: string): void {
    if (this.updateContent) {
      this.updateContent.content = html;
    }
  }
}
