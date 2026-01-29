import { Component } from "@angular/core";
import { Legalresource } from "../../../../../Model/Legalresource/legalresource";
import { Language } from "../../../../../Model/language";
import { APP_CONSTANTS } from "../../../../../constants";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LegalResourceService } from "../../../../../Services/Legalresource/legal-resource.service";
import { LanguageService } from "../../../../../Services/language.service";
import Swal from "sweetalert2";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-updateractificationstatus",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./updateractificationstatus.component.html",
  styleUrl: "./updateractificationstatus.component.css",
})
export class UpdateractificationstatusComponent {
  updateContent: Legalresource | null = null;

  languageList: Language[] = [];
  uploadError: string = "";
  previewImageUrl: string | ArrayBuffer | null = null;
  formSubmitted = false;
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  selectedImageFile?: File;
  constructor(
    private route: ActivatedRoute,
    private legalService: LegalResourceService,
    private router: Router,
    private languageService: LanguageService,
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
          this.previewImageUrl = this.getImageUrl(data.fileUrl);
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

    if (form.invalid || !this.updateContent || this.uploadError) return;

    this.legalService.updateLegalResource(this.updateContent).subscribe(
      res => {
        Swal.fire({
          title: "Success",
          text: "Ratification Content Updated Successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        }).then(() => {
          form.reset();
          this.router.navigate([
            "/admin/manage-legalresource/internationaltreaties/ractificationstatusdashboard",
          ]);
        });
      },
      error => {
        Swal.fire({
          title: "Error",
          text: "Failed to Add Ratification Content",
          icon: "error",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        });
      },
    );
  }
  onImageSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file || !file.type.startsWith("image/")) {
      this.uploadError = "Please select a valid image file.";
      return;
    }

    const reader = new FileReader();
    reader.onload = e => (this.previewImageUrl = e.target?.result || null);
    reader.readAsDataURL(file);

    const oldFileName = this.updateContent?.fileUrl
      ? this.updateContent.fileUrl.split("/").pop()
      : null;

    if (!oldFileName) {
      const formData = new FormData();
      formData.append("file", file);

      this.legalService.uploadImage(formData).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.fileUrl = res.fileName;
          }
          this.uploadError = "";
        },
        error: err => {
          console.error("Upload failed:", err);
          this.uploadError = "Image upload failed. Try again.";
        },
      });
    } else {
      // Update existing image
      this.legalService.updateImage(file, oldFileName).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.fileUrl = res.fileName;
          }
          this.uploadError = "";
        },
        error: err => {
          console.error("Image update failed:", err);
          this.uploadError = "Image upload failed. Try again.";
        },
      });
    }
  }

  getImageUrl(imagePath?: string): string {
    console.log({ fnPath: imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "" });

    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }
  updateContentFromEditor(html: string): void {
    if (this.updateContent) {
      this.updateContent.content = html;
    }
  }
}
