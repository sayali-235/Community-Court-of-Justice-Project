import { Component } from "@angular/core";
import { CaseService } from "../../../Services/case/case.service";
import { Case } from "../../../Model/Casesanddecision/case";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { RouterModule } from "@angular/router";
import { NgxPaginationModule } from "ngx-pagination";
import { LanguageService } from "../../../Services/language.service";
import { TranslateModule } from "@ngx-translate/core";
@Component({
  selector: "app-decisionofcourtpage",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, NgxPaginationModule, TranslateModule],
  templateUrl: "./decisionofcourtpage.component.html",
  styleUrl: "./decisionofcourtpage.component.css",
})
export class DecisionofcourtpageComponent {
  page: number = 1;
  itemsPerPage: number = 10;
  cases: Case[] = [];
  filteredCases: Case[] = [];
  selectedType: string = "";
  language: number = 1;

  constructor(
    private caseService: CaseService,
    private languageService: LanguageService,
  ) {}

  ngOnInit() {
    this.language = parseInt(localStorage.getItem("language") || "1");
    this.caseService.getAllCases().subscribe(data => {
      this.cases = data.filter(c => c.languageId === this.language);
      this.filteredCases = this.cases;
    });
  }

  filterByType() {
    if (this.selectedType) {
      const typeVariants = this.selectedType.split("|").map(t => t.trim().toLowerCase());

      this.filteredCases = this.cases.filter(
        c => c.typeofDecision && typeVariants.includes(c.typeofDecision.toLowerCase()),
      );
    } else {
      this.filteredCases = this.cases;
    }
  }

  download(cases: Case): void {
    const fileUrl = cases.documentPath;

    if (!fileUrl) {
      console.warn("File URL is missing.");
      return;
    }

    const fileName = fileUrl.split("/").pop();
    if (!fileName) {
      console.warn("Filename could not be extracted.");
      return;
    }

    this.caseService.downloadFile(fileName).subscribe({
      next: (blob: Blob) => {
        const downloadUrl = window.URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = downloadUrl;
        a.download = fileName;
        a.click();
        URL.revokeObjectURL(downloadUrl);
      },
      error: err => {
        console.error("Download failed:", err);
      },
    });
  }
}
