import { Component, OnInit } from "@angular/core";
import { Faq } from "../../../Model/faq/faq";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { FaqService } from "../../../Services/faq/faq.service";
import { FormsModule, NgForm } from "@angular/forms";
import { Language } from "../../../Model/language";
import { LanguageService } from "../../../Services/language.service";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import Swal from "sweetalert2";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-updatefaq",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./updatefaq.component.html",
  styleUrl: "./updatefaq.component.css",
})
export class UpdatefaqComponent implements OnInit {
  searchedFaq: Faq | null = null;
  languageList: Language[] = [];
  formSubmitted: boolean = false;
  constructor(
    private route: ActivatedRoute,
    private faqService: FaqService,
    private router: Router,
    private languageservice: LanguageService,
  ) {}

  ngOnInit(): void {
    this.getAllLangs();
    const faqId = this.route.snapshot.queryParamMap.get("faqId");
    if (faqId) {
      this.loadFaqById(parseInt(faqId));
    }
    // Load language list for dropdown
  }

  loadFaqById(id: number): void {
    this.faqService.getFAQById(id).subscribe({
      next: data => {
        data.fAQId = id; // ✅ Ensure ID is present
        this.searchedFaq = data;
        console.log("searched:", this.searchedFaq);
      },
      error: err => {
        console.error("Error loading FAQ:", err);
        alert("Could not load FAQ.");
      },
    });
  }

  getAllLangs(): void {
    this.languageservice.getLanguages().subscribe(languages => {
      this.languageList = languages;
    });
  }

  updateFaq(form: NgForm): void {
    // this.formSubmitted = true;
    // if (form.invalid) {
    //   return;
    // }
    if (form.valid && this.searchedFaq) {
      console.log("Sending update with FAQ:", this.searchedFaq); // ✅ Check faqId is set

      this.faqService.updateFAQ(this.searchedFaq).subscribe({
        next: data => {
          this.searchedFaq = data;

          Swal.fire({
            title: "Success!",
            text: "FAQ updated successfully.",
            icon: "success",
            timer: 3000,
            showConfirmButton: false,
          }).then(() => {
            this.router.navigate(["/admin/manage-FAQ/faqsdashboard"]);
          });
        },
        error: err => {
          console.error("Error updating FAQ:", err);

          Swal.fire({
            title: "Error!",
            text: "Failed to update FAQ. Please try again.",
            icon: "error",
            timer: 3000,
            showConfirmButton: false,
          });
        },
      });
    }
  }

  goBack(): void {
    this.router.navigate(["/faqsdashboard"]);
  }

  updateContentFromEditor(html: string): void {
    if (this.searchedFaq) {
      this.searchedFaq.answer = html;
    }
  }
}
