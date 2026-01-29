import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import {
  FormBuilder,
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";
import { AdminTableComponent } from "../common/admin-table/admin-table/admin-table.component";
import { Multimedia } from "../../Model/multimedia";
import { Publication } from "../../Model/publication/publication";
import { MultimediaService } from "../../Services/multimedia.service";
import { AuthService } from "../../Services/auth/auth.service";
import { LegalResourceService } from "../../Services/Legalresource/legal-resource.service";
import { CommanAlert } from "../../commonFunctions";
import { APP_CONSTANTS } from "../../constants";
import { NgxPaginationModule } from "ngx-pagination";

@Component({
  selector: "app-search-document",
  standalone: true,
  imports: [
    ReactiveFormsModule,
    FormsModule,
    CommonModule,
    // AdminTableComponent,
    FormsModule,
    CommonModule,
    NgxPaginationModule,
  ],
  templateUrl: "./search-document.component.html",
  styleUrl: "./search-document.component.css",
})
export class SearchDocumentComponent implements OnInit {
  searchForm!: FormGroup;
  // headers = [
  //   { key: "title", label: "Title" },
  //   { key: "Document Name", label: "Document Name" },
  //   { key: "Document Type", label: "Document Type" },
  //   { key: "Year", label: "Year" },
  // ];

  // constructor(private fb: FormBuilder) {}

  // ngOnInit(): void {
  //   this.searchForm = this.fb.group({
  //     documentName: ["", Validators.required],
  //     fromDate: [""],
  //     toDate: [""],
  //   });
  // }

  page: number = 1;
  itemsPerPage: number = 10;
  documents: any[] = [];
  publicationdata: Publication[] = [];
  language: number = 1;
  authToken: string | null = null;
  filteredDocuments: any[] = [];
  searchText: string = "";
  // todayString: string = new Date().toISOString().split("T")[0];
  todayString: string = "";
  minToDate: string = "";
  isSearched: boolean = false;

  constructor(
    private multimediaService: MultimediaService,
    private authService: AuthService,
    private legalresourceservice: LegalResourceService,
    private fb: FormBuilder,
  ) {}

  private formatDateToString(date: Date): string {
    return date.toISOString().split("T")[0];
  }

  ngOnInit(): void {
    // this.getAllMultimdeia();
    this.todayString = this.formatDateToString(new Date());
    this.searchForm = this.fb.group({
      documentName: [""],
      fromDate: [""],
      toDate: new FormControl({ value: "", disabled: true }),
    });
    // Watch for changes to enable toDate dynamically
    this.searchForm.get("fromDate")?.valueChanges.subscribe((fromDate: string) => {
      const toDateControl = this.searchForm.get("toDate");

      if (fromDate) {
        this.minToDate = fromDate;
        toDateControl?.enable();
      } else {
        this.minToDate = "";
        toDateControl?.disable();
        toDateControl?.setValue("");
      }
    });
    // this.onFromDateChange();
    this.getAllPublication();
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    this.language = parseInt(localStorage.getItem("language") || "1");
    this.multimediaService.getPublicationByType("various_documents").subscribe({
      next: data => {
        this.publicationdata = data; // 👈 Fix here
        console.log({ publicationdata: this.publicationdata });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  onSubmit(): void {
    if (this.searchForm.valid) {
      console.log("Form Values:", this.searchForm.value);
      // Add actual search logic here

      if (!this.searchForm.value.documentName || this.searchForm.value.documentName.trim() === "") {
        this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
      }

      const text = this.searchForm.value.documentName.trim().toLowerCase() || "";
      console.log({ text });
      // fromDate: "2025-05-01"
      // toDate: "2025-05-30"
      const fromDateStr = this.searchForm.value.fromDate;
      const toDateStr = this.searchForm.value.toDate;

      const fromDate = fromDateStr ? new Date(fromDateStr) : null;
      const toDate = toDateStr ? new Date(toDateStr) : null;

      if (text === "" && fromDate === null && toDate === null) {
        // If no search text, show all PDFs
        this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
      } else {
        // Search only within PDF documents
        // this.filteredDocuments = this.documents.filter(
        //   doc => this.isPDF(doc.filePath) && doc.title?.toLowerCase().includes(text),
        // );
        // Case 1: Text only (no date)
        if (text && !fromDate && !toDate) {
          this.getAllPublication(text);
        }

        // Case 2: Date range only (no text)
        else if (!text && !this.isSearched && fromDate && toDate) {
          // Filter existing data already loaded in this.documents
          this.filteredDocuments = this.documents.filter(doc => {
            if (!this.isPDF(doc.filePath)) return false;
            if (!doc.publicationDate) return false;

            const pubDate = new Date(doc.publicationDate);
            return pubDate >= fromDate && pubDate <= toDate;
          });
        }

        // Case 3: Both text and date range
        else if ((text || this.isSearched) && fromDate && toDate) {
          this.multimediaService.getAllPublication(text).subscribe(docs => {
            this.documents = docs;

            this.filteredDocuments = docs.filter(doc => {
              if (!this.isPDF(doc.filePath)) return false;
              if (!doc.publicationDate) return false;

              const pubDate = new Date(doc.publicationDate);
              return pubDate >= fromDate && pubDate <= toDate;
            });
          });
        }

        // Case 4: Neither text nor dates → just show all PDFs
        else {
          this.getAllPublication();
        }

        // this.filteredDocuments = this.documents.filter(doc => {
        //     // Only PDFs
        //     if (!this.isPDF(doc.filePath)) return false;

        //     // If fromDate & toDate are provided
        //     if (fromDate && toDate) {
        //       if (!doc.publicationDate) return false; // Exclude null dates

        //       const pubDate = new Date(doc.publicationDate);
        //       const inRange = pubDate >= fromDate && pubDate <= toDate;

        //       // Also filter by text if provided
        //       // const matchesText = doc.title?.toLowerCase().includes(text);
        //       // return inRange && matchesText;
        //       return inRange
        //     }

        //     // If no date filter, just filter by text
        //     const matchesText = doc.title?.toLowerCase().includes(text);
        //     return matchesText;
        //   });
      }

      console.log({ "this.filteredDocuments": this.filteredDocuments });
      this.isSearched = true;
    }
  }

  onFromDateChange(): void {
    const fromDate = this.searchForm.get("fromDate")?.value;
    console.log({ "searchForm.get('toDate')?.enabled": this.searchForm.get("toDate")?.enabled });

    if (fromDate) {
      this.searchForm.get("toDate")?.enable();
      this.searchForm.get("toDate")?.setValue(""); // Clear old value if needed
    } else {
      this.searchForm.get("toDate")?.disable();
      this.searchForm.get("toDate")?.setValue(""); // Reset toDate when fromDate is cleared
    }
  }
  getImageUrl(imagePath: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }

  // getAllMultimdeia() {
  //   this.multimediaService.getMultimedia().subscribe(docs => {
  //     this.documents = docs;
  //     this.filteredDocuments = [...docs];
  //   });
  // }

  getAllPublication(text: string = "") {
    if (text !== "") {
      this.multimediaService.getAllPublication(text).subscribe(docs => {
        this.documents = docs;
        this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
      });
    } else {
      this.multimediaService.getAllPublication().subscribe(docs => {
        this.documents = docs;
        this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
      });
    }
  }

  checkInput() {
    if (!this.searchText || this.searchText.trim() === "") {
      this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
    }
  }

  onSearch() {
    const text = this.searchText.trim().toLowerCase();

    if (!text) {
      // If no search text, show all PDFs
      this.filteredDocuments = this.documents.filter(doc => this.isPDF(doc.filePath));
    } else {
      // Search only within PDF documents
      this.filteredDocuments = this.documents.filter(
        doc => this.isPDF(doc.filePath) && doc.title?.toLowerCase().includes(text),
      );
    }
  }

  download(filePath: string): void {
    if (!filePath) {
      console.warn("File path is missing.");
      return;
    }

    const fileName = filePath.split("/").pop();
    if (!fileName) {
      console.warn("Filename could not be extracted.");
      return;
    }

    this.legalresourceservice.downloadFile(fileName).subscribe({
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

  isPDF(filePath: string | undefined): boolean {
    return !!filePath && filePath.toLowerCase().endsWith(".pdf");
  }

  formatDate(dateStr: any): any {
    if (!dateStr) {
      return dateStr;
    }
    const date = new Date(dateStr);
    const day = String(date.getDate()).padStart(2, "0");
    const month = String(date.getMonth() + 1).padStart(2, "0"); // months are 0-based
    const year = date.getFullYear();
    return `${day}/${month}/${year}`;
  }
}
