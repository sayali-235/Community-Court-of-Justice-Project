import { Component, OnInit } from "@angular/core";
import { Judge } from "../../../../Model/structureofcourt/judge";
import { Language } from "../../../../Model/language";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../../Services/language.service";
import { JudgeService } from "../../../../Services/judge.service";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-addjudge",
  standalone: true,
  imports: [RouterModule, CommonModule, FormsModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./addjudge.component.html",
  styleUrl: "./addjudge.component.css",
})
export class AddjudgeComponent implements OnInit {
  newContent: Judge = new Judge();
  languageList: Language[] = [];
  selectedImageFile?: File;
  imageError: string = "";
  submitted: boolean = false;
  menusId: number = 0;
  judgeType: string = "Current";
  routeurl: string = "";
  previewImageUrl: string | null = null;
  constructor(
    private router: Router,
    private languageService: LanguageService,
    private judgeService: JudgeService,
    private route: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    const paramId = this.route.snapshot.queryParamMap.get("id");
    if (paramId) {
      this.menusId = +paramId;
    }

    const typeParam = this.route.snapshot.queryParamMap.get("type");
    if (
      typeParam &&
      (typeParam.toLowerCase() === "current" || typeParam.toLowerCase() === "former")
    ) {
      this.judgeType = typeParam.charAt(0).toUpperCase() + typeParam.slice(1).toLowerCase();
    }

    this.routeurl = `/judge/${this.judgeType.toLowerCase()}`;
    this.newContent.judgeType = this.judgeType;

    this.languageService.getLanguages().subscribe({
      next: langs => {
        this.languageList = langs;
      },
      error: err => {
        console.error("Failed to load languages", err);
      },
    });
  }

  addJudges(form: NgForm): void {
    if (!this.newContent.imageUrl || this.imageError) {
      this.imageError = this.imageError || "Image is required.";
      return;
    }
    if (form.valid) {
      this.submitted = true;
      console.log("Submitting Judge Object:", this.newContent);

      this.judgeService.addJudge(this.newContent).subscribe(
        res => {
          Swal.fire({
            title: "Success",
            text: "Judge Content Added Successfully!",
            icon: "success",
            timer: 3000,
            showConfirmButton: false,
            timerProgressBar: false,
          }).then(() => {
            form.reset();
            this.router.navigate(
              [`/admin/manage-judges/judgedashboard/${this.judgeType.toLowerCase()}`],
              {
                queryParams: {
                  id: this.menusId,
                  type: this.judgeType.toLowerCase(),
                },
              },
            );
          });
        },
        error => {
          Swal.fire({
            title: "Error",
            text: "Failed to Add Judge Content",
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
    this.router.navigate(["/admin/manage-judges/judgedashboard"], {
      queryParams: { id: this.menusId, type: this.judgeType.toLowerCase() },
    });
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file) {
      const fileType = file.type;

      if (fileType.startsWith("image/")) {
        const formData = new FormData();
        formData.append("file", file);

        this.judgeService.uploadImage(formData).subscribe({
          next: res => {
            this.newContent.imageUrl = res.fileName;
            this.imageError = "";
            console.log("Judge image uploaded:", res.fileName);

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
        this.imageError = "Invalid Image";
        this.previewImageUrl = null;
        this.newContent.imageUrl = "";
      }
    }
  }

  updateContentFromEditor(html: string): void {
    this.newContent.biography = html;
  }
}
