import { Component, OnInit } from "@angular/core";
import { Causeorganogram } from "../../../../Model/structureofcourt/causeorganogram";
import { Language } from "../../../../Model/language";
import { APP_CONSTANTS } from "../../../../constants";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { CauseorganogramService } from "../../../../Services/causeorganogram.service";
import { LanguageService } from "../../../../Services/language.service";
import Swal from "sweetalert2";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";

@Component({
  selector: "app-updateorganogram",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./updateorganogram.component.html",
  styleUrls: ["./updateorganogram.component.css"],
})
export class UpdateorganogramComponent implements OnInit {
  updateOrganograms: Causeorganogram = {};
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
    const organogramId = this.route.snapshot.queryParamMap.get("id");
    if (organogramId) {
      this.loadOrganogramById(parseInt(organogramId, 10));
    }
    this.getAllLanguages();
  }

  loadOrganogramById(id: number): void {
    this.organogramService.getOrganogramById(id).subscribe({
      next: data => {
        this.updateOrganograms = { ...data, id };
        if (data.filePath) {
          this.previewOldFileUrl = this.getSanitizedFileUrl(data.filePath);
        }
      },
      error: err => {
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

  updateOrganogram(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid || !this.updateOrganograms) return;
    this.organogramService.updateOrganogram(this.updateOrganograms).subscribe(
      res => {
        Swal.fire({
          title: "Success",
          text: "Organogram Content Updated Successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        }).then(() => {
          form.reset();
          this.router.navigate(["/admin/manage-organogram/organogramdashboard"]);
        });
      },
      error => {
        Swal.fire({
          title: "Error",
          text: "Failed to Update Organogram Content",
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

    const oldFileName = this.updateOrganograms?.filePath
      ? this.updateOrganograms.filePath.split("/").pop()
      : null;

    const formData = new FormData();
    formData.append("file", file);

    const extension = file.name.split(".").pop()?.toLowerCase() || "";
    const isPreviewable = ["pdf", "png", "jpg", "jpeg"].includes(extension);

    if (!oldFileName) {
      this.organogramService.uploadFile(formData).subscribe({
        next: res => {
          if (this.updateOrganograms) {
            this.updateOrganograms.filePath = res.fileName;
          }

          if (isPreviewable) {
            this.previewImageUrl = this.getSanitizedFileUrl(res.fileName);
          } else {
            this.previewImageUrl = null;
          }

          this.uploadError = "";
        },
        error: err => {
          this.uploadError = "File upload failed. Try again.";
        },
      });
    } else {
      this.organogramService.updateFile(file, oldFileName).subscribe({
        next: res => {
          if (this.updateOrganograms) {
            this.updateOrganograms.filePath = res.fileName;
          }

          if (isPreviewable) {
            this.previewNewFileUrl = this.getSanitizedFileUrl(res.fileName);
          } else {
            this.previewNewFileUrl = null;
          }

          this.uploadError = "";
        },
        error: err => {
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
    if (this.updateOrganograms) {
      this.updateOrganograms.description = html;
    }
  }
}
