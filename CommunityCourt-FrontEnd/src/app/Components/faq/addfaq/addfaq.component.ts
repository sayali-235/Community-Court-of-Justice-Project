import { Component } from "@angular/core";
import { Router } from "@angular/router";
import { FaqService } from "../../../Services/faq/faq.service";
import { FormsModule, NgForm } from "@angular/forms";
import { Faq } from "../../../Model/faq/faq";
import { CommonModule } from "@angular/common";
import { LanguageService } from "../../../Services/language.service";
import { Language } from "../../../Model/language";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import Swal from "sweetalert2";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-addfaq",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./addfaq.component.html",
  styleUrl: "./addfaq.component.css",
})
export class AddfaqComponent {
  newFaq: Faq = new Faq();
  faq?: Faq[];
  languageList: Language[] = [];

  constructor(
    private router: Router,
    private faqService: FaqService,
    private languageservice: LanguageService,
  ) {}

  ngOnInit(): void {
    this.languageservice.getLanguages().subscribe(languages => {
      this.languageList = languages;
    });
  }

  addFAQ(form: NgForm) {
    if (form.invalid) {
      // This triggers validation messages
      form.control.markAllAsTouched();
      return;
    }
    if (form.valid) {
      this.faqService.addFAQ(this.newFaq).subscribe({
        next: data => {
          this.faq?.push(data);
          form.reset();
          Swal.fire({
            title: "Success!",
            text: "FAQ added successfully.",
            icon: "success",
            timer: 3000,
            showConfirmButton: false,
          }).then(() => {
            this.router.navigate(["/admin/manage-FAQ/faqsdashboard"]);
          });
        },
        error: err => {
          console.error("Failed to add FAQ:", err);
          Swal.fire({
            title: "Error!",
            text: "Failed to add FAQ. Please try again.",
            icon: "error",
            timer: 3000,
            showConfirmButton: false,
          });
        },
      });
    } else {
      Swal.fire({
        title: "Validation Error",
        text: "Please fill in all required fields before submitting.",
        icon: "warning",
        timer: 3000,
        showConfirmButton: false,
      });
    }
  }

  goBack() {
    this.router.navigate(["/faqsdashboard"]);
  }
  updateContentFromEditor(html: string): void {
    if (this.newFaq) {
      this.newFaq.answer = html;
    }
  }
}
