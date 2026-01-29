import { Component } from "@angular/core";
import { Legalresource } from "../../../../Model/Legalresource/legalresource";
import { Language } from "../../../../Model/language";
import { Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../Services/language.service";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { LegalResourceService } from "../../../../Services/Legalresource/legal-resource.service";
import { CommonModule } from "@angular/common";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";
import { APP_CONSTANTS } from "../../../../constants";

@Component({
  selector: "app-addcourtrules",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, TextEditorComponent, BackButtonComponent],
  templateUrl: "./addcourtrules.component.html",
  styleUrl: "./addcourtrules.component.css",
})
export class AddcourtrulesComponent {
  newContent: Legalresource = new Legalresource();
  imageError: string = "";
  languageList: Language[] = [];
  readonly MENU_ID = 23;
  readonly PAGE_TYPE = "Court Rules";
  previewImageUrl: SafeResourceUrl | null = null;
  isImage: boolean = false;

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

  addCourtRules(form: NgForm): void {
    if (form.valid) {
      this.newContent.menuId = this.MENU_ID;
      this.newContent.pageType = this.PAGE_TYPE;

      this.newContent.languageId = Number(this.newContent.languageId);

      this.legealresourceService.addLegalResource(this.newContent).subscribe(
        res => {
          Swal.fire({
            title: "Success",
            text: "Court Rules Content Added Successfully!",
            icon: "success",
            timer: 3000,
            showConfirmButton: false,
            timerProgressBar: false,
          }).then(() => {
            form.reset();
            this.router.navigate(["/admin/manage-legalresource/courtrules"]);
          });
        },
        error => {
          Swal.fire({
            title: "Error",
            text: "Failed to Add Court Rules Content",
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

    if (file) {
      const fileType = file.type;
      this.isImage = fileType.startsWith("image/");

      if (fileType.startsWith("image/") || fileType === "application/pdf") {
        const formData = new FormData();
        formData.append("file", file);

        this.legealresourceService.uploadImage(formData).subscribe({
          next: res => {
            this.newContent.fileUrl = res.fileName;
            this.imageError = "";

            const reader = new FileReader();
            reader.onload = () => {
              this.previewImageUrl = this.getSanitizedFileUrl(res.fileName);
            };

            reader.readAsDataURL(file);
          },
          error: err => {
            console.error("File upload failed", err);
            this.imageError = "Failed to upload file.";
            this.previewImageUrl = null;
          },
        });
      } else {
        this.imageError = "Only image or PDF files are allowed.";
        this.previewImageUrl = null;
      }
    }
  }
  getSanitizedFileUrl(fileName: string): SafeResourceUrl {
    const fullUrl = `${APP_CONSTANTS.apiBaseUrl}/${fileName}`;
    return this.sanitizer.bypassSecurityTrustResourceUrl(fullUrl);
  }

  goBack(): void {
    this.router.navigate(["/admin/manage-legalresource/courtrules"]);
  }

  updateContentFromEditor(html: string): void {
    this.newContent.content = html;
  }
}
