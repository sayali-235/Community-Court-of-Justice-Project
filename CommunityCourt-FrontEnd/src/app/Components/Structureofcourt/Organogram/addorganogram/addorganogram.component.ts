import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { FormsModule, NgForm } from "@angular/forms";
import { Router, RouterModule } from "@angular/router";
import { Causeorganogram } from "../../../../Model/structureofcourt/causeorganogram";
import { Language } from "../../../../Model/language";
import { LanguageService } from "../../../../Services/language.service";
import { CauseorganogramService } from "../../../../Services/causeorganogram.service";
import Swal from "sweetalert2";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";
import { APP_CONSTANTS } from "../../../../constants";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";

@Component({
  selector: "app-addorganogram",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./addorganogram.component.html",
  styleUrl: "./addorganogram.component.css",
})
export class AddorganogramComponent {
  newContent: Causeorganogram = new Causeorganogram();
  imageError: string = "";
  languageList: Language[] = [];
  submitted = false;
  selectedFile: File | null = null;
  previewImageUrl: string | null = null;
  constructor(
    private router: Router,
    private languageService: LanguageService,
    private organogramService: CauseorganogramService,
    private sanitizer: DomSanitizer,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  addOrganogram(form: NgForm): void {
    this.submitted = true;

    if (
      form.valid &&
      this.newContent.description &&
      this.newContent.description.trim() !== "" &&
      this.selectedFile
    ) {
      this.newContent.typeofPage = "Organogram";
      this.organogramService.addCauseOrganogram(this.newContent, "Organogram").subscribe(
        res => {
          Swal.fire({
            title: "Success",
            text: "Organogram Content Added Successfully!",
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
            text: "Failed to Add Organogram Content",
            icon: "error",
            timer: 3000,
            showConfirmButton: false,
            timerProgressBar: false,
          });
        },
      );
    }

    if (!this.selectedFile) {
      this.imageError = "File is required.";
    }
  }

  goBack() {
    this.router.navigate(["/admin/manage-organogram/organogramdashboard"]);
  }
  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file) {
      const formData = new FormData();
      formData.append("file", file);
      this.selectedFile = file;

      this.organogramService.uploadFile(formData).subscribe({
        next: res => {
          this.newContent.filePath = res.fileName;
          this.imageError = "";
          this.previewImageUrl = this.getFullFilePath(); // <-- Add this line
        },
        error: err => {
          this.imageError = "Failed to upload file.";
        },
      });
    } else {
      this.imageError = "Please select a valid file.";
    }
  }

  getFullFilePath(): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${this.newContent.filePath}`;
  }

  getSanitizedFilePath(): SafeResourceUrl {
    return this.sanitizer.bypassSecurityTrustResourceUrl(this.getFullFilePath());
  }

  updateContentFromEditor(html: string): void {
    this.newContent.description = html;
  }
}
