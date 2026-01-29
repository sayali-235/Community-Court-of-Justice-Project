import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { Router, RouterModule } from "@angular/router";
import { Legalresource } from "../../../../../Model/Legalresource/legalresource";
import { Language } from "../../../../../Model/language";
import { LanguageService } from "../../../../../Services/language.service";
import { LegalResourceService } from "../../../../../Services/Legalresource/legal-resource.service";
import { NgForm, FormsModule } from "@angular/forms";
import Swal from "sweetalert2";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../../shared/text-editor/text-editor.component";
import { APP_CONSTANTS } from "../../../../../constants";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";

@Component({
  selector: "app-addfulltexttreaties",
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./addfulltexttreaties.component.html",
  styleUrl: "./addfulltexttreaties.component.css",
})
export class AddfulltexttreatiesComponent implements OnInit {
  newContent: Legalresource = new Legalresource();
  imageError: string = "";
  languageList: Language[] = [];
  readonly MENU_ID = 24;
  readonly PAGE_TYPE = "Full-Text Treaties";
  selectedFile: File | null = null;
  previewImageUrl: string | null = null;
  submitted = false;
  constructor(
    private router: Router,
    private languageService: LanguageService,
    private legealresourceService: LegalResourceService,
    private sanitizer: DomSanitizer,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  addFullText(form: NgForm): void {
    if (!this.newContent.fileUrl || this.imageError) {
      return;
    }

    if (form.valid) {
      this.newContent.pageType = this.PAGE_TYPE;
      this.newContent.menuId = this.MENU_ID;

      this.legealresourceService.addLegalResource(this.newContent).subscribe(
        res => {
          Swal.fire({
            title: "Success",
            text: "Full-Text Treaties Content Added Successfully!",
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
            text: "Failed to Add Full-Text Treaties Content",
            icon: "error",
            timer: 3000,
            showConfirmButton: false,
            timerProgressBar: false,
          });
        },
      );
    }
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (!file) {
      this.imageError = "Please select a valid file.";
      return;
    }

    const fileType = file.type;

    if (fileType !== "application/pdf") {
      this.imageError = "Invalid file type.  ";
      this.selectedFile = null;
      this.previewImageUrl = null;
      this.newContent.fileUrl = "";
      return;
    }

    this.imageError = "";

    const formData = new FormData();
    formData.append("file", file);
    this.selectedFile = file;

    this.legealresourceService.uploadFile(formData).subscribe({
      next: res => {
        this.newContent.fileUrl = res.fileName;
        this.previewImageUrl = this.getFullFilePath();
      },
      error: err => {
        console.error("File upload failed", err);
        this.imageError = "Failed to upload file.";
      },
    });
  }

  getFullFilePath(): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${this.newContent.fileUrl}`;
  }

  getSanitizedFilePath(): SafeResourceUrl {
    return this.sanitizer.bypassSecurityTrustResourceUrl(this.getFullFilePath());
  }
  goBack(): void {
    this.router.navigate(["/admin/manage-structure/structureofcourtdashboard"]);
  }

  updateContentFromEditor(html: string): void {
    this.newContent.content = html;
  }
}
