import { Component } from "@angular/core";
import { Legalresource } from "../../../../../Model/Legalresource/legalresource";
import { Language } from "../../../../../Model/language";
import { Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../../Services/language.service";
import { LegalResourceService } from "../../../../../Services/Legalresource/legal-resource.service";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-addractificationstatus",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./addractificationstatus.component.html",
  styleUrl: "./addractificationstatus.component.css",
})
export class AddractificationstatusComponent {
  newContent: Legalresource = new Legalresource();
  imageError: string = "";
  languageList: Language[] = [];
  readonly MENU_ID = 24;
  readonly PAGE_TYPE = "Ratification status";
  previewImageUrl: string | null = null;
  constructor(
    private router: Router,
    private languageService: LanguageService,
    private legealresourceService: LegalResourceService,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  addRactification(form: NgForm): void {
    if (this.imageError) {
      return;
    }

    if (form.valid) {
      this.newContent.pageType = this.PAGE_TYPE;
      this.newContent.menuId = this.MENU_ID;

      this.newContent.languageId = Number(this.newContent.languageId);
      this.legealresourceService.addLegalResource(this.newContent).subscribe(
        res => {
          Swal.fire({
            title: "Success",
            text: "Ratification Content Added Successfully!",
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
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file) {
      const fileType = file.type;
      if (fileType.startsWith("image/")) {
        const formData = new FormData();
        formData.append("file", file);
        this.legealresourceService.uploadImage(formData).subscribe({
          next: res => {
            this.newContent.fileUrl = res.fileName;
            this.imageError = "";

            const reader = new FileReader();
            reader.onload = () => {
              this.previewImageUrl = reader.result as string;
            };
            reader.readAsDataURL(file);
          },
          error: err => {
            console.error("Image upload failed", err);
            this.imageError = "Failed to upload image.";
          },
        });
      } else {
        this.imageError = "Invalid Image ";
        this.previewImageUrl = null;
      }
    }
  }

  goBack(): void {
    this.router.navigate([
      "/admin/manage-legalresource/internationaltreaties/ractificationstatusdashboard",
    ]);
  }

  updateContentFromEditor(html: string): void {
    this.newContent.content = html;
  }
}
