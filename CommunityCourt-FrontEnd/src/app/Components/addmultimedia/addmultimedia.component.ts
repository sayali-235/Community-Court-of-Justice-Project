import { Component } from "@angular/core";
import { CommanAlert } from "../../commonFunctions";
import { MultimediaService } from "../../Services/homepage/multimedia.service";
import { Router, RouterModule } from "@angular/router";
import { Multimedia } from "../../Model/multimedia";
import { CommonModule, NgForOf, NgIf } from "@angular/common";
import { FormsModule, NgForm } from "@angular/forms";
import { BackButtonComponent } from "../../shared/back-button/back-button.component";
import { Language } from "../../Model/language";
import { LanguageService } from "../../Services/language.service";
import { TextEditorComponent } from "../../shared/text-editor/text-editor.component";
import Swal from "sweetalert2";

@Component({
  selector: "app-addmultimedia",
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    BackButtonComponent,
    NgForOf,
    NgIf,
    TextEditorComponent,
  ],
  templateUrl: "./addmultimedia.component.html",
  styleUrls: ["./addmultimedia.component.css"],
})
export class AddmultimediaComponent {
  newMultimedia: Multimedia = {};
  languageList: Language[] = [];
  submitted = false;
  imageUploadError = "";
  fileTypes: string[] = ["image", "video", "audio", "pdf"];
  uniqueTitles: string[] = [];
  selectedTitle: string = "";
  newMultimedias = {
    title: "",
  };
  selectedFiles: File[] = [];
  previewFiles: any[] = [];
  allMultimediaItems: Multimedia[] = [];
  titleSearchTerm: string = "";
  filteredTitles: string[] = [];
  showDropdown: boolean = false;
  isAddingNewTitle: boolean = false;

  constructor(
    private multimediaService: MultimediaService,
    private router: Router,
    private languageService: LanguageService,
  ) {}
  ngOnInit(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });

    this.multimediaService.getMultimedia().subscribe(res => {
      this.allMultimediaItems = res;
      const titleSet = new Set<string>();
      res.forEach(item => {
        if (item.title) {
          titleSet.add(item.title.trim());
        }
      });
      this.uniqueTitles = Array.from(titleSet);
      this.filteredTitles = [...this.uniqueTitles]; // initially show all titles
    });
  }

  filterTitles() {
    const search = this.titleSearchTerm.toLowerCase().trim();
    this.filteredTitles = this.uniqueTitles.filter(title => title.toLowerCase().includes(search));

    // Reset selectedTitle if user typed something different
    if (this.selectedTitle.toLowerCase() !== this.titleSearchTerm.toLowerCase()) {
      this.selectedTitle = "";
    }

    if (this.isAddingNewTitle) {
      this.isAddingNewTitle = false;
    }
  }

  selectTitle(title: string) {
    this.selectedTitle = title;
    this.titleSearchTerm = title;
    this.newMultimedia.title = title;
    this.isAddingNewTitle = false;
    this.showDropdown = false;

    const existing = this.allMultimediaItems.find(item => item.title === title);
    this.newMultimedia.description = existing?.description || "";
  }

  selectNewTitleOption() {
    this.isAddingNewTitle = true;
    this.selectedTitle = "__new__"; // use a hidden internal value
    this.titleSearchTerm = ""; // let user type manually

    this.newMultimedia.title = "";
    this.newMultimedia.description = "";
    this.showDropdown = false;
  }

  onBlurDropdown() {
    setTimeout(() => {
      this.showDropdown = false;
    }, 200);
  }

  loadTitles() {
    this.multimediaService.getMultimedia().subscribe(res => {
      const titleSet = new Set<string>();
      res.forEach(item => {
        if (item.title) {
          titleSet.add(item.title.trim());
        }
      });
      this.uniqueTitles = Array.from(titleSet);
    });
  }

  onTitleChange() {
    if (this.selectedTitle !== "__new__") {
      this.newMultimedia.title = this.selectedTitle;
      const selected = this.allMultimediaItems.find(item => item.title === this.selectedTitle);
      this.newMultimedia.description = selected ? selected.description : "";
    } else {
      this.newMultimedia.title = "";
      this.newMultimedia.description = "";
    }
  }

  onMultipleFilesSelected(event: Event): void {
    this.previewFiles = []; // Clear previous previews
    this.imageUploadError = "";

    const target = event.target as HTMLInputElement;
    if (target.files) {
      const files = Array.from(target.files);
      const validFiles: File[] = [];

      files.forEach(file => {
        const type = file.type;

        if (type.startsWith("image/") || type.startsWith("audio/") || type.startsWith("video/")) {
          validFiles.push(file);

          const reader = new FileReader();
          reader.onload = (e: any) => {
            let fileType = "";
            if (type.startsWith("image/")) fileType = "image";
            else if (type.startsWith("video/")) fileType = "video";
            else if (type.startsWith("audio/")) fileType = "audio";

            this.previewFiles.push({
              url: e.target.result,
              type: fileType,
              name: file.name,
            });
          };
          reader.readAsDataURL(file);
        } else {
          this.imageUploadError = "Only images, videos, and audio files are allowed.";
        }
      });

      this.selectedFiles = validFiles;
    }
  }

  get titleErrorMessage(): string | null {
    if (!this.submitted) return null;

    const typed = this.titleSearchTerm.trim();

    if (!this.selectedTitle && !this.isAddingNewTitle && typed === "") {
      // No input or selection at all
      return "Title is required";
    }

    if (!this.selectedTitle && !this.isAddingNewTitle && typed !== "") {
      // Typed but not selected and not adding new
      return "Please select or add new title";
    }

    if (
      this.isAddingNewTitle &&
      (!this.newMultimedia.title || this.newMultimedia.title.trim() === "")
    ) {
      return "Title is required";
    }

    return null;
  }

  addMultimedia(form: NgForm): void {
    this.submitted = true;

    const typed = this.titleSearchTerm.trim();

    const isValidTitle =
      (this.isAddingNewTitle && this.newMultimedia.title?.trim() !== "") ||
      (!this.isAddingNewTitle &&
        this.selectedTitle.trim() !== "" &&
        typed === this.selectedTitle.trim());

    if (form.invalid || !this.selectedFiles?.length || !isValidTitle) {
      return;
    }

    const titleToSave = this.isAddingNewTitle
      ? this.newMultimedia.title!.trim()
      : this.selectedTitle!.trim();

    const baseData = {
      title: titleToSave,
      languageId: this.newMultimedia.languageId,
      description: this.newMultimedia.description,
    };

    let completed = 0;
    let failed = 0;

    this.selectedFiles.forEach(file => {
      const detectedType = this.detectFileType(file);

      const formData = new FormData();
      formData.append("file", file);

      this.multimediaService.uploadFile(formData).subscribe({
        next: (uploadResponse: { fileName: string }) => {
          const filePath = uploadResponse.fileName;

          const metadata = new FormData();
          metadata.append("title", baseData.title!);
          metadata.append("languageId", baseData.languageId!.toString());
          metadata.append("description", baseData.description || "");
          metadata.append("filePath", filePath);
          metadata.append("fileType", detectedType);

          this.multimediaService.addMultimedia(metadata).subscribe({
            next: () => {
              completed++;
              this.checkUploadCompletion(completed + failed, this.selectedFiles.length);
            },
            error: () => {
              failed++;
              this.checkUploadCompletion(completed + failed, this.selectedFiles.length);
            },
          });
        },
        error: () => {
          failed++;
          this.checkUploadCompletion(completed + failed, this.selectedFiles.length);
        },
      });
    });
  }

  checkUploadCompletion(processed: number, total: number): void {
    if (processed === total) {
      Swal.fire({
        icon: "success",
        title: "Added!",
        text: "Multimedia files Added successfully.",
        timer: 3000,
        showConfirmButton: false,
        timerProgressBar: false,
        willClose: () => {
          this.router.navigate(["/admin/manage-multimedia/multimediadashboard"]);
        },
      });
    }
  }

  detectFileType(file: File): string {
    const mimeType = file.type;

    if (mimeType.startsWith("image/")) return "image";
    if (mimeType.startsWith("video/")) return "video";
    if (mimeType.startsWith("audio/")) return "audio";
    if (mimeType === "application/pdf") return "pdf";
    return "unknown";
  }

  updateContentFromEditor(html: string): void {
    this.newMultimedia.description = html;
  }

  onFileTypeChange(): void {
    if (!this.newMultimedia.fileType) {
      // Clear file-related fields when file type is deselected
      this.newMultimedia.filePath = "";
      this.imageUploadError = "";
    } else {
      // Reset error when user selects a new file type
      this.imageUploadError = "";
    }
  }
}
