import { Component, OnInit } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";
import { BrowseCaseService } from "../../../../Services/browsecases/browse-case.service";
import { LanguageService } from "../../../../Services/language.service";
import Swal from "sweetalert2";
@Component({
  selector: "app-addbrowsecase",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent],
  templateUrl: "./addbrowsecase.component.html",
  styleUrl: "./addbrowsecase.component.css",
})
export class AddbrowsecaseComponent implements OnInit {
  submitted = false;
  languageList: any[] = [];

  browseCase: {
    LanguageId: number | null;
    country: string;
    judgeRapporteur: string;
    NatureOfCase: string;
    content: string;
  } = {
    LanguageId: null,
    country: "",
    judgeRapporteur: "",
    NatureOfCase: "",
    content: "",
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private browsecaseservice: BrowseCaseService,
    private languageService: LanguageService,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe({
      next: data => (this.languageList = data),
      error: err => console.error("Failed to load languages:", err),
    });
  }

  onSubmit(form: NgForm): void {
    this.submitted = true;
    if (form.invalid) {
      Swal.fire("Error", "Please fill all required fields.", "error");
      return;
    }

    const payload = {
      browseCaseDto: {
        ...this.browseCase,
        LanguageId: parseInt(this.browseCase.LanguageId?.toString() || "0", 10),
        CreatedBy: 1,
        UpdatedBy: 1,
        CreatedAt: new Date().toISOString(),
        UpdatedAt: new Date().toISOString(),
      },
    };

    this.browsecaseservice.createBrowseCase(payload).subscribe({
      next: () => {
        Swal.fire("Success", "Browse Case added successfully!", "success");
        form.resetForm();
        this.router.navigate(["/admin/view-browse-cases"]);
      },
      error: err => {
        console.error("Error creating Browse Case:", err);
        if (err.status === 400 && err.error?.errors) {
          const validationMessages = Object.entries(err.error.errors)
            .map(([field, messages]) => `${field}: ${(messages as string[]).join(", ")}`)
            .join("\n");
          Swal.fire("Validation Error", validationMessages, "error");
        } else {
          Swal.fire("Error", "Failed to add browse case.", "error");
        }
      },
    });
  }
}
