import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { FormsModule, NgForm } from "@angular/forms";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";
import { Causeorganogram } from "../../../Model/structureofcourt/causeorganogram";
import { Language } from "../../../Model/language";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";
import { APP_CONSTANTS } from "../../../constants";
import { CauseorganogramService } from "../../../Services/causeorganogram.service";
import { LanguageService } from "../../../Services/language.service";
import Swal from "sweetalert2";

@Component({
  selector: "app-updatecauselist",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./updatecauselist.component.html",
  styleUrl: "./updatecauselist.component.css",
})
export class UpdatecauselistComponent {
  updateContent: Causeorganogram = {};
  languageList: Language[] = [];
  uploadError: string = "";
  previewImageUrl: SafeResourceUrl | null = null;
  previewOldFileUrl: SafeResourceUrl | null = null;
  previewNewFileUrl: SafeResourceUrl | null = null;
  formSubmitted = false;
  baseUrl = APP_CONSTANTS.apiBaseUrl;

  constructor(
    private route: ActivatedRoute,
    private organogramService: CauseorganogramService,
    private router: Router,
    private languageService: LanguageService,
    private sanitizer: DomSanitizer,
  ) {}

  ngOnInit(): void {
    const causeListId = this.route.snapshot.queryParamMap.get("id");
    if (causeListId) {
      this.loadCauseListById(parseInt(causeListId, 10));
    }
    this.getAllLanguages();
  }

  loadCauseListById(id: number): void {
    this.organogramService.getOrganogramById(id).subscribe({
      next: data => {
        this.updateContent = { ...data, id };
        if (data.filePath) {
          this.previewOldFileUrl = this.getSanitizedFileUrl(data.filePath);
        }
      },
      error: err => {
        console.error("Error loading organogram:", err);
        Swal.fire("Error", "Could not load organogram.", "error");
      },
    });
  }

  getAllLanguages(): void {
    this.languageService.getLanguages().subscribe({
      next: langs => {
        this.languageList = langs;
      },
      error: err => {
        console.error("Error fetching languages:", err);
      },
    });
  }

  updateCauseList(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid || !this.updateContent) return;

    this.organogramService.updateOrganogram(this.updateContent).subscribe(
      res => {
        Swal.fire({
          title: "Success",
          text: "Causelist Content Updated Successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        }).then(() => {
          form.reset();
          this.router.navigate(["/admin/manage-case-desicions/causelistdashboard"]);
        });
      },
      error => {
        Swal.fire({
          title: "Error",
          text: "Failed to Update Causelist Content",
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

    const oldFileName = this.updateContent?.filePath
      ? this.updateContent.filePath.split("/").pop()
      : null;

    const formData = new FormData();
    formData.append("file", file);

    const extension = file.name.split(".").pop()?.toLowerCase() || "";
    const isPreviewable = ["pdf", "png", "jpg", "jpeg"].includes(extension);

    if (!oldFileName) {
      this.organogramService.uploadFile(formData).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.filePath = res.fileName;
          }

          if (isPreviewable) {
            this.previewImageUrl = this.getSanitizedFileUrl(res.fileName);
          } else {
            this.previewImageUrl = null;
          }

          this.uploadError = "";
        },
        error: err => {
          console.error("Upload failed:", err);
          this.uploadError = "File upload failed. Try again.";
        },
      });
    } else {
      this.organogramService.updateFile(file, oldFileName).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.filePath = res.fileName;
          }

          if (isPreviewable) {
            this.previewNewFileUrl = this.getSanitizedFileUrl(res.fileName);
          } else {
            this.previewNewFileUrl = null;
          }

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
      this.updateContent.description = html;
    }
  }
}
