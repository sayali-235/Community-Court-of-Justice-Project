import { Component, OnInit } from "@angular/core";
import { Judge } from "../../../../Model/structureofcourt/judge";
import { Language } from "../../../../Model/language";
import { APP_CONSTANTS } from "../../../../constants";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { JudgeService } from "../../../../Services/judge.service";
import { LanguageService } from "../../../../Services/language.service";
import Swal from "sweetalert2";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-updatejudge",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./updatejudge.component.html",
  styleUrl: "./updatejudge.component.css",
})
export class UpdatejudgeComponent implements OnInit {
  updateContent: Judge = {};
  languageList: Language[] = [];
  uploadError: string = "";
  previewImageUrl: string | ArrayBuffer | null = null;
  contentType: string = "";
  formSubmitted = false;
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  menusId: number = 0;
  judgeType: string = "Current";
  routeurl: string = "";
  constructor(
    private route: ActivatedRoute,
    private judgeService: JudgeService,
    private router: Router,
    private languageService: LanguageService,
  ) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {
      const paramId = params.get("id");
      const typeParam = params.get("type");

      if (paramId) {
        this.menusId = +paramId;
      }

      if (
        typeParam &&
        (typeParam.toLowerCase() === "current" || typeParam.toLowerCase() === "former")
      ) {
        this.judgeType = typeParam.charAt(0).toUpperCase() + typeParam.slice(1).toLowerCase();
      }

      this.routeurl = `/judge/${this.judgeType.toLowerCase()}`;
      this.updateContent.judgeType = this.judgeType;

      if (paramId) {
        this.loadJudgeById(parseInt(paramId));
      }

      this.getAllLanguages();
    });
  }

  loadJudgeById(id: number): void {
    this.judgeService.getJudgeById(id).subscribe({
      next: data => {
        this.updateContent = { ...data, id: id };
        if (data.imageUrl) {
          this.previewImageUrl = this.getImageUrl(data.imageUrl);
        }
      },
      error: err => {
        Swal.fire("Error", "Could not load content.", "error");
      },
    });
  }

  getAllLanguages(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  updateJudge(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid || !this.updateContent) return;

    this.judgeService.updateJudge(this.updateContent).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "Judge Content Updated Successfully!",
          icon: "success",
          showConfirmButton: false,
          timer: 3000,
        }).then(() => {
          const rawType = this.updateContent.judgeType || this.judgeType;
          const typeSegment = rawType.toLowerCase();
          console.log("Redirecting to:", typeSegment, this.menusId);

          this.router.navigateByUrl(
            `/admin/manage-judges/judgedashboard/${typeSegment}?id=${this.menusId}`,
          );
        });
      },
      error: err => {
        Swal.fire({
          title: "Error",
          text: "Failed to Update Judge Content",
          icon: "error",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        });
      },
    });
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

    const oldFileName = this.updateContent?.imageUrl
      ? this.updateContent.imageUrl.split("/").pop()
      : null;

    if (!oldFileName) {
      const formData = new FormData();
      formData.append("file", file);

      this.judgeService.uploadImage(formData).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.imageUrl = res.fileName;
          }
          this.uploadError = "";
        },
        error: err => {
          this.uploadError = "Image upload failed. Try again.";
        },
      });
    } else {
      this.judgeService.updateImage(file, oldFileName).subscribe({
        next: res => {
          if (this.updateContent) {
            this.updateContent.imageUrl = res.fileName;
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
    console.log({ fnPath: imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "" });

    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }
  updateContentFromEditor(html: string): void {
    if (this.updateContent) {
      this.updateContent.biography = html;
    }
  }
}
