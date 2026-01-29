import { Component } from "@angular/core";
import { Structurecontent } from "../../../../Model/structureofcourt/structurecontent";
import { Language } from "../../../../Model/language";
import { Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../Services/language.service";
import { StructureofcourtService } from "../../../../Services/structureofcourt.service";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-addstructurecourtpage",
  standalone: true,
  imports: [CommonModule, RouterModule, BackButtonComponent, FormsModule, TextEditorComponent],
  templateUrl: "./addstructurecourtpage.component.html",
  styleUrl: "./addstructurecourtpage.component.css",
})
export class AddstructurecourtpageComponent {
  newContent: Structurecontent = new Structurecontent();
  contentType: string = "";
  planningContent: string = "";
  communicationContent: string = "";
  imageError: string = "";
  languageList: Language[] = [];
  previewImageUrl: string | null = null;
  showPlanning: boolean = false;
  showCommunication: boolean = false;

  constructor(
    private router: Router,
    private languageService: LanguageService,
    private structureofCourtService: StructureofcourtService,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }
  isImageValid(): boolean {
    return !!this.newContent.imagePath && !this.imageError;
  }

  addStructureContent(form: NgForm): void {
    if (!this.isImageValid()) {
      this.imageError = this.imageError || "Please upload a valid image.";
      return;
    }
    if (form.valid) {
      this.structureofCourtService.addStructureContent(this.newContent).subscribe(
        res => {
          Swal.fire({
            title: "Success",
            text: " Structure of Court Content Added Successfully!",
            icon: "success",
            timer: 3000,
            showConfirmButton: false,
            timerProgressBar: false,
          }).then(() => {
            form.reset();
            this.router.navigate(["/admin/manage-structure/structureofcourtdashboard"]);
          });
        },
        error => {
          Swal.fire({
            title: "Error",
            text: "Failed to Add Structure of Court Content",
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

    if (!file) return;

    const isImage = file.type.startsWith("image/");

    if (!isImage) {
      this.previewImageUrl = null;
      this.newContent.imagePath = "";
      this.imageError = "Invalid Image ";
      return;
    }

    this.imageError = "";
    const formData = new FormData();
    formData.append("file", file);

    this.structureofCourtService.uploadImage(formData).subscribe({
      next: res => {
        this.newContent.imagePath = res.fileName;
        const reader = new FileReader();
        reader.onload = () => {
          this.previewImageUrl = reader.result as string;
        };
        reader.readAsDataURL(file);
      },
      error: () => {
        this.imageError = "Failed to upload image.";
      },
    });
  }

  goBack(): void {
    this.router.navigate(["/admin/manage-structure/structureofcourtdashboard"]);
  }
  updateContentFromEditor(html: string): void {
    this.newContent.content = html;
  }
}
