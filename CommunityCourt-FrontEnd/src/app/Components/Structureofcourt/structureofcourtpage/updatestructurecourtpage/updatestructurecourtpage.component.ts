import { Component } from "@angular/core";
import { Structurecontent } from "../../../../Model/structureofcourt/structurecontent";
import { Language } from "../../../../Model/language";
import { APP_CONSTANTS } from "../../../../constants";
import { ActivatedRoute, Router } from "@angular/router";
import { StructureofcourtService } from "../../../../Services/structureofcourt.service";
import { LanguageService } from "../../../../Services/language.service";
import Swal from "sweetalert2";
import { FormsModule, NgForm } from "@angular/forms";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-updatestructurecourtpage",
  standalone: true,
  imports: [BackButtonComponent, CommonModule, FormsModule, TextEditorComponent],
  templateUrl: "./updatestructurecourtpage.component.html",
  styleUrl: "./updatestructurecourtpage.component.css",
})
export class UpdatestructurecourtpageComponent {
  updateContent: Structurecontent = {};
  languageList: Language[] = [];
  uploadError: string = "";
  previewImageUrl: string | ArrayBuffer | null = null;
  contentType: string = "";
  formSubmitted = false;
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  selectedImageFile?: File;
  showDefault = false;
  showPlanning = false;
  showCommunication = false;

  constructor(
    private route: ActivatedRoute,
    private structureofcourtService: StructureofcourtService,
    private router: Router,
    private languageService: LanguageService,
  ) {}

  ngOnInit(): void {
    const contentId = this.route.snapshot.queryParamMap.get("id");
    if (contentId) {
      this.loadStructureContentById(parseInt(contentId));
    }
    this.showPlanning = !!this.updateContent.planningMonitoringAndInformation?.trim();
    this.showCommunication = !!this.updateContent.communicationAndInformation?.trim();
    this.getAllLanguages();
  }

  loadStructureContentById(id: number): void {
    this.structureofcourtService.getStructureContentById(id).subscribe({
      next: data => {
        this.updateContent = { ...data, id: id };

        if (data.content) {
          this.showDefault = true;
        }
        if (data.planningMonitoringAndInformation) {
          this.showPlanning = true;
        }
        if (data.communicationAndInformation) {
          this.showCommunication = true;
        }

        this.updateContent.content = data.content || "";
        this.updateContent.planningMonitoringAndInformation =
          data.planningMonitoringAndInformation || "";
        this.updateContent.communicationAndInformation = data.communicationAndInformation || "";

        if (data.imagePath) {
          this.previewImageUrl = this.getImageUrl(data.imagePath);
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

  updateStructureContents(form: NgForm): void {
    this.formSubmitted = true;

    if (form.invalid || !this.updateContent || this.uploadError) return;

    if (!this.showPlanning) {
      this.updateContent.planningMonitoringAndInformation = null;
    }

    if (!this.showCommunication) {
      this.updateContent.communicationAndInformation = null;
    }

    if (!this.showPlanning && !this.showCommunication) {
      this.updateContent.content = this.updateContent.content || undefined;
    }

    this.structureofcourtService.updateStructureContent(this.updateContent).subscribe(
      res => {
        Swal.fire({
          title: "Success",
          text: "Strucutre of Court Content Updated Successfully!",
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
          text: "Failed to Update Structure of Court Content",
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

    const oldFileName = this.updateContent?.imagePath
      ? this.updateContent.imagePath.split("/").pop()
      : null;

    if (!oldFileName) {
      const formData = new FormData();
      formData.append("file", file);

      this.structureofcourtService.uploadImage(formData).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.imagePath = res.fileName;
          }
          this.uploadError = "";
        },
        error: err => {
          this.uploadError = "Image upload failed. Try again.";
        },
      });
    } else {
      this.structureofcourtService.updateImage(file, oldFileName).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.imagePath = res.fileName;
          }
          this.uploadError = "";
        },
        error: err => {
          this.uploadError = "Image upload failed. Try again.";
        },
      });
    }
  }
  getImageUrl(imagePath?: string): string {
    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }
  updateContentFromEditor(html: string): void {
    if (this.updateContent) {
      this.updateContent.content = html;
    }
  }
}
