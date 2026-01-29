import { Component, OnInit } from "@angular/core";
import { Noticeregistration } from "../../../Model/noticeregistration/noticeregistration";
import { ActivatedRoute, Router } from "@angular/router";
import { MultimediaService } from "../../../Services/multimedia.service";
import { LanguageService } from "../../../Services/language.service";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";
import { Publication } from "../../../Model/publication/publication";
import { APP_CONSTANTS } from "../../../constants";
import { AboutusService } from "../../../Services/aboutus.service";
import { FormsModule, NgForm } from "@angular/forms";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { CommonModule, Location } from "@angular/common";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";
import Swal from "sweetalert2";
import { Language } from "../../../Model/language";

@Component({
  selector: "app-addpublicationdashboard",
  standalone: true,
  imports: [BackButtonComponent, CommonModule, FormsModule, TextEditorComponent],
  templateUrl: "./addpublicationdashboard.component.html",
  styleUrl: "./addpublicationdashboard.component.css",
})
export class AddpublicationdashboardComponent implements OnInit {
  publication: Publication = {}; // renamed for clarity
  isEditMode = false;
  submitted = false;
  fileUploadError = "";
  languageList: Language[] = [];
  types: any[] = [];
  previewImageUrl: string | null = null;
  existingFileName = "";
  type = "";
  routeurl = "";
  menusId = 0;
  pageTitle = "";
  selectedType = "";

  typeTitleMap: Record<string, string> = {
    law_report: "Law Report",
    annual_report: "Annual Report",
    bulletin: "Bulletin",
    various_documents: "Various Documents",
    newsletter: "Newsletter",
    other_publications: "Other Publications",
  };

  private validTypes = [
    "law_report",
    "annual_report",
    "bulletin",
    "various_documents",
    "newsletter",
    "other_publications",
  ];

  constructor(
    private route: ActivatedRoute,
    private multimediaService: MultimediaService,
    private languageService: LanguageService,
    private sanitizer: DomSanitizer,
    private aboutusService: AboutusService,
    private router: Router,
  ) {}

  ngOnInit(): void {
    // Subscribe to query params changes
    this.route.queryParamMap.subscribe(params => {
      const typeParam = params.get("type")?.toLowerCase() || "";
      this.type = this.validTypes.includes(typeParam) ? typeParam : "law_report";
      this.selectedType = this.type;

      const idParam = params.get("id");
      this.menusId = idParam ? +idParam : 0;

      this.routeurl = `/publication/${this.type}`;
      this.publication.type = this.type;

      this.loadPublicationsByType(this.type);
      if (!this.menusId) {
        this.type = this.validTypes.includes(typeParam) ? typeParam : "law_report";
        this.selectedType = this.type;
        this.publication.type = this.type;
        this.pageTitle = this.typeTitleMap[this.selectedType] || "Publication";
      }

      if (this.menusId) {
        this.isEditMode = true;
        this.loadPublication(this.menusId);
      } else {
        this.isEditMode = false;
      }

      console.log("Current Type:", this.type, "Menus ID:", this.menusId);
    });

    this.loadLanguages();
    this.loadTypes();
  }

  loadPublicationsByType(type: string): void {
    // Example: fetch publications by type if needed
    console.log("Loading publications for type:", type);
    // this.multimediaService.getPublications(type).subscribe(...);
  }

  loadTypes(): void {
    this.multimediaService.getTypes().subscribe({
      next: (types: any) => (this.types = types),
      error: err => console.error("Failed to load types", err),
    });
  }

  loadLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: langs => (this.languageList = langs),
      error: err => console.error("Failed to load languages", err),
    });
  }

  loadPublication(id: number): void {
    this.multimediaService.getPublicationById(id).subscribe({
      next: (res: Publication) => {
        this.publication = res;

        // ✅ SET TYPE FROM RESPONSE
        if (res.type && this.validTypes.includes(res.type.toLowerCase())) {
          this.type = res.type.toLowerCase();
          this.selectedType = res.type.toLowerCase();
          this.pageTitle = this.typeTitleMap[this.selectedType] || "Publication";
        }

        if (this.publication.filePath) {
          const fileName = this.publication.filePath.split("/").pop();
          this.existingFileName = fileName ?? "Uploaded File";

          const imageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
          const lowerPath = this.publication.filePath.toLowerCase();

          if (imageExtensions.some(ext => lowerPath.endsWith(ext))) {
            this.previewImageUrl = `${APP_CONSTANTS.apiBaseUrl}/${this.publication.filePath}`;
          } else {
            this.previewImageUrl = null;
          }
        }
      },
      error: err => console.error("Failed to load publication", err),
    });
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;

    const allowedTypes = ["image/png", "image/jpeg", "image/jpg", "image/webp", "application/pdf"];

    if (!allowedTypes.includes(file.type)) {
      this.fileUploadError = "Only images or PDF are allowed.";
      return;
    }

    const isImage = file.type.startsWith("image/");
    const oldFileName = this.publication?.filePath
      ? this.publication.filePath.split("/").pop()
      : null;

    if (oldFileName) {
      // Use update API if old file exists
      this.aboutusService.updateImage(file, oldFileName).subscribe({
        next: res => {
          this.publication.filePath = res.fileName;
          this.existingFileName = res.fileName;
          this.fileUploadError = "";
          console.log("File updated. Path:", res.fileName);

          // Show preview if image
          if (isImage) {
            const reader = new FileReader();
            reader.onload = () => {
              this.previewImageUrl = reader.result as string;
            };
            reader.readAsDataURL(file);
          } else {
            this.previewImageUrl = null;
          }
        },
        error: err => {
          console.error("File update failed:", err);
          this.fileUploadError = "File update failed. Try again.";
        },
      });
    } else {
      // Use upload API if no old file
      const formData = new FormData();
      formData.append("file", file);

      this.aboutusService.uploadImage(formData).subscribe({
        next: res => {
          this.publication.filePath = res.fileName;
          this.existingFileName = res.fileName;
          this.fileUploadError = "";
          console.log("File uploaded. Path:", res.fileName);

          if (isImage) {
            const reader = new FileReader();
            reader.onload = () => {
              this.previewImageUrl = reader.result as string;
            };
            reader.readAsDataURL(file);
          } else {
            this.previewImageUrl = null;
          }
        },
        error: err => {
          console.error("File upload failed:", err);
          this.fileUploadError = "File upload failed. Try again.";
        },
      });
    }
  }

  getFullFilePath(): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${this.publication.filePath}`;
  }

  getSanitizedFilePath(): SafeResourceUrl {
    return this.sanitizer.bypassSecurityTrustResourceUrl(this.getFullFilePath());
  }

  onSubmit(form: NgForm): void {
    this.submitted = true;

    // Standard form validation
    if (form.invalid) return;

    // Custom validation: either description or filePath must be present
    const hasDescription = this.publication.description?.trim();
    const hasFile = !!this.publication.filePath;

    if (!hasDescription && !hasFile) {
      return;
    }

    if (this.isEditMode) {
      this.multimediaService.updatePublication(this.publication).subscribe({
        next: () => {
          Swal.fire({
            icon: "success",
            title: "Success",
            text: "Publication updated successfully",
            timer: 2000,
            showConfirmButton: false,
          }).then(() => {
            this.router.navigate([`/admin/manage-publication/publicationdashboard/${this.type}`], {
              queryParams: { id: this.menusId },
            });
          });
        },
        error: () => {
          Swal.fire("Error", "Failed to update publication", "error");
        },
      });
    } else {
      this.multimediaService.addPublication(this.publication).subscribe({
        next: () => {
          Swal.fire({
            icon: "success",
            title: "Success",
            text: "Publication added successfully",
            timer: 3000,
            showConfirmButton: false,
          }).then(() => {
            this.router.navigate([`/admin/manage-publication/publicationdashboard/${this.type}`], {
              queryParams: { id: this.menusId },
            });
          });
        },
        error: () => {
          Swal.fire("Error", "Failed to add publication", "error");
        },
      });
    }
  }

  goBack(): void {
    this.router.navigate(["/admin/manage-publication/publicationdashboard"], {
      queryParams: { id: this.menusId, type: this.type },
    });
  }

  updateContentFromEditor(html: string): void {
    this.publication.description = html;
  }

  isPdfFile(): boolean {
    return this.existingFileName?.toLowerCase().endsWith(".pdf") || false;
  }

  isWordFile(): boolean {
    return (
      this.existingFileName?.toLowerCase().endsWith(".doc") ||
      this.existingFileName?.toLowerCase().endsWith(".docx") ||
      false
    );
  }

  hasPreview(): boolean {
    return !!this.previewImageUrl || !!this.existingFileName;
  }
}
