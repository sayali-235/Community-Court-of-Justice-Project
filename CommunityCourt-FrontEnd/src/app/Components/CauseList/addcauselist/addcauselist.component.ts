import { Component } from "@angular/core";
import { Causeorganogram } from "../../../Model/structureofcourt/causeorganogram";
import { Language } from "../../../Model/language";
import { Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../Services/language.service";
import { CauseorganogramService } from "../../../Services/causeorganogram.service";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";
import { APP_CONSTANTS } from "../../../constants";

@Component({
  selector: "app-addcauselist",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./addcauselist.component.html",
  styleUrl: "./addcauselist.component.css",
})
export class AddcauselistComponent {
  newContent: Causeorganogram = new Causeorganogram();
  imageError: string = "";
  languageList: Language[] = [];
  submitted = false;
  previewImageUrl: string | null = null;
  selectedFile: File | null = null;
  constructor(
    private router: Router,
    private languageService: LanguageService,
    private causelistService: CauseorganogramService,
    private sanitizer: DomSanitizer,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  addCauseList(form: NgForm): void {
    this.submitted = true;

    if (form.valid) {
      this.newContent.typeofPage = "CauseList";
      this.causelistService.addCauseOrganogram(this.newContent, "CauseList").subscribe(
        res => {
          Swal.fire({
            title: "Success",
            text: "Causelist Content Added Successfully!",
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
            text: "Failed to add Causelist Content",
            icon: "error",
            timer: 3000,
            showConfirmButton: false,
            timerProgressBar: false,
          });
        },
      );
    }
  }

  goBack() {
    this.router.navigate(["/admin/manage-case-desicions/causelistdashboard"]);
  }

  updateContentFromEditor(html: string): void {
    this.newContent.description = html;
  }
  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file) {
      const formData = new FormData();
      formData.append("file", file);
      this.selectedFile = file;

      this.causelistService.uploadFile(formData).subscribe({
        next: res => {
          this.newContent.filePath = res.fileName;
          this.imageError = "";
          this.previewImageUrl = this.getFullFilePath();
        },
        error: err => {
          console.error("File upload failed", err);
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
}
