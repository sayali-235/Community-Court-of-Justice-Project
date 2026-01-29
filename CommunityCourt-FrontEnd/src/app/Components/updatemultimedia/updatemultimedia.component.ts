import { Component, OnInit } from "@angular/core";
import { Multimedia } from "../../Model/multimedia";
import { Language } from "../../Model/language";
import { APP_CONSTANTS } from "../../constants";
import { ActivatedRoute, Router } from "@angular/router";
import { MultimediaService } from "../../Services/homepage/multimedia.service";
import { LanguageService } from "../../Services/language.service";
import Swal from "sweetalert2";
import { FormsModule, NgForm } from "@angular/forms";
import { BackButtonComponent } from "../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";
import { DomSanitizer, SafeResourceUrl, SafeUrl } from "@angular/platform-browser";
import { TextEditorComponent } from "../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-updatemultimedia",
  standalone: true,
  imports: [BackButtonComponent, CommonModule, FormsModule, TextEditorComponent],
  templateUrl: "./updatemultimedia.component.html",
  styleUrls: ["./updatemultimedia.component.css"],
})
export class UpdatemultimediaComponent implements OnInit {
  allRelatedEntries: Multimedia[] = [];
  updateMultimediaContent: Multimedia = {};
  languageList: Language[] = [];
  fileUploadError: string = "";
  fileUploadErrorMap: { [id: number]: string } = {};
  previewImageUrl: string | ArrayBuffer | SafeUrl | null = null;
  previewPdfUrl: SafeResourceUrl | null = null;
  formSubmitted = false;
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  selectedFile: File | null = null;
  previewImageMap: { [id: number]: string | ArrayBuffer | null } = {};
  previewPdfMap: { [id: number]: SafeResourceUrl | null } = {};
  isremoved = false;

  constructor(
    private route: ActivatedRoute,
    private multimediaService: MultimediaService,
    private router: Router,
    private languageService: LanguageService,
    private sanitizer: DomSanitizer,
  ) {}

  ngOnInit(): void {
    const multimediaId = this.route.snapshot.queryParamMap.get("id");
    if (multimediaId) {
      this.loadMultimediaAndRelated(parseInt(multimediaId));
    }
    this.getAllLanguages();
  }

  loadMultimediaAndRelated(id: number): void {
    this.multimediaService.getMultimediaById(id).subscribe({
      next: data => {
        this.updateMultimediaContent = { ...data };
        this.previewFile(data);
        this.multimediaService.getMultimedia().subscribe({
          next: all => {
            this.allRelatedEntries = all.filter(
              item => item.title === this.updateMultimediaContent.title,
            );
          },
          error: err => {
            console.error("Error loading all multimedia:", err);
          },
        });
      },
      error: err => {
        console.error("Error loading multimedia:", err);
        Swal.fire("Error", "Could not load multimedia.", "error");
      },
    });
  }

  getAllLanguages(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  updateMultimedia(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid) return;

    const updateRequests = this.allRelatedEntries.map(entry => {
      const baseData = {
        id: entry.id!,
        title: this.updateMultimediaContent.title!,
        languageId: this.updateMultimediaContent.languageId!,
        description: this.updateMultimediaContent.description || "",
        filePath: this.isremoved ? null : entry.filePath, // Set filePath to null if the file is removed
        fileType: entry.fileType!,
      };
      console.log("Updating entry with languageId:", baseData.languageId);

      const fileToUpload = entry.file as File | undefined;

      if (fileToUpload) {
        const oldFileName = entry.filePath?.split("/").pop() || null;

        if (oldFileName) {
          return this.multimediaService
            .updateImage(fileToUpload, oldFileName)
            .toPromise()
            .then((updateResponse: { fileName: string }) => {
              const filePath = updateResponse.fileName;
              const updateForm = new FormData();
              updateForm.append("id", baseData.id.toString());
              updateForm.append("title", baseData.title);
              updateForm.append("languageId", baseData.languageId.toString());
              console.log("Updating entry with languageId:", baseData.languageId);

              updateForm.append("description", baseData.description);
              updateForm.append("filePath", filePath);
              updateForm.append("fileType", entry.fileType!);
              return this.multimediaService.updateMultimedia(updateForm).toPromise();
            });
        } else {
          // Upload new file if no old file name found
          const uploadForm = new FormData();
          uploadForm.append("file", fileToUpload);

          return this.multimediaService
            .uploadFile(uploadForm)
            .toPromise()
            .then((uploadResponse: { fileName: string }) => {
              const filePath = uploadResponse.fileName;
              const updateForm = new FormData();
              updateForm.append("id", baseData.id.toString());
              updateForm.append("title", baseData.title);
              updateForm.append("languageId", baseData.languageId.toString());
              updateForm.append("description", baseData.description);
              updateForm.append("filePath", filePath);
              updateForm.append("fileType", entry.fileType!);
              return this.multimediaService.updateMultimedia(updateForm).toPromise();
            });
        }
      } else if (this.isremoved) {
        // If the file was removed, send null filePath to backend
        const updateForm = new FormData();
        updateForm.append("id", baseData.id.toString());
        updateForm.append("title", baseData.title);
        updateForm.append("languageId", baseData.languageId.toString());
        updateForm.append("description", baseData.description);
        updateForm.append("filePath", ""); // Or use null depending on your backend handling
        updateForm.append("fileType", entry.fileType!);
        return this.multimediaService.updateMultimedia(updateForm).toPromise();
      } else {
        const updateForm = new FormData();
        updateForm.append("id", baseData.id.toString());
        updateForm.append("title", baseData.title);
        updateForm.append("languageId", baseData.languageId.toString());
        updateForm.append("description", baseData.description);
        updateForm.append("filePath", baseData.filePath || ""); // keep existing file path
        updateForm.append("fileType", baseData.fileType);

        return this.multimediaService.updateMultimedia(updateForm).toPromise();
      }

      return undefined;
    });

    Promise.all(updateRequests)
      .then(() => {
        Swal.fire({
          title: "Updated!",
          text: "Multimedia files updated successfully",
          icon: "success",
          showCancelButton: false,
          showConfirmButton: false,
          timer: 3000,
          timerProgressBar: false,
        }).then(() => this.router.navigate(["/admin/manage-multimedia/multimediadashboard"]));
      })
      .catch(error => {
        console.error("Update failed:", error);
        Swal.fire({
          title: "Error",
          text: "Failed to update multimedia files",
          icon: "error",
          showCancelButton: false,
          showConfirmButton: false,
          timer: 3000,
          timerProgressBar: false,
        }).then(() => this.router.navigate(["/admin/manage-multimedia/multimediadashboard"]));
      });
  }

  onFileSelected(event: any, item: Multimedia): void {
    const file: File = event.target.files[0];
    if (!file || !item || item.id === undefined) return;

    const mimeType = file.type;
    let fileType = "";

    if (mimeType.startsWith("image/")) {
      fileType = "image";
    } else if (mimeType.startsWith("video/")) {
      fileType = "video";
    } else if (mimeType.startsWith("audio/")) {
      fileType = "audio";
    } else {
      this.fileUploadErrorMap[item.id] = "Unsupported file type";
      return;
    }

    // Clear error if valid
    delete this.fileUploadErrorMap[item.id];

    item.fileType = fileType;
    item.file = file;

    const reader = new FileReader();
    reader.onload = () => {
      this.previewImageMap[item.id!] = reader.result as string;
    };
    reader.readAsDataURL(file);
  }

  previewFile(entry: Multimedia): void {
    // if (entry.fileType === "pdf") {
    //   this.previewPdfUrl = this.sanitizer.bypassSecurityTrustResourceUrl(
    //     this.getImageUrl(entry.filePath),
    //   );
    // } else
    if (entry.fileType === "image") {
      const filePath = this.getImageUrl(entry.filePath);
      this.previewImageUrl = this.sanitizer.bypassSecurityTrustUrl(filePath);
    } else {
      this.previewImageUrl = null;
      this.previewPdfUrl = null;
    }
  }

  previewRawFile(file: File, fileType: string): void {
    // if (fileType === "pdf") {
    //   const url = URL.createObjectURL(file);
    //   this.previewPdfUrl = this.sanitizer.bypassSecurityTrustResourceUrl(url);
    // } else
    if (fileType === "image") {
      const reader = new FileReader();
      reader.onload = e => (this.previewImageUrl = reader.result);
      reader.readAsDataURL(file);
    } else {
      this.previewImageUrl = null;
      this.previewPdfUrl = null;
    }
  }

  getImageUrl(path?: string): string {
    return path ? `${APP_CONSTANTS.apiBaseUrl}/${path}` : "";
  }

  // getSafePdfUrl(filePath: string | undefined): SafeResourceUrl {
  //   return this.sanitizer.bypassSecurityTrustResourceUrl(this.getImageUrl(filePath));
  // }

  removeFile(item: Multimedia): void {
    const oldFileName = item.filePath?.split("/").pop();

    if (!oldFileName) {
      Swal.fire("Error", "No file to delete", "error");
      return;
    }

    this.multimediaService.deleteFile(oldFileName).subscribe({
      next: () => {
        Swal.fire("Deleted!", "File has been deleted.", "success");

        this.isremoved = true;
        // Clear file info from local item object
        item.filePath = undefined;
        item.file = undefined;
        item.fileType = undefined;

        // Clear preview for this item
        if (item.id !== undefined) {
          delete this.previewImageMap[item.id];
          delete this.previewPdfMap[item.id];
        }

        // If current update content matches, clear preview there too
        if (this.updateMultimediaContent && this.updateMultimediaContent.id === item.id) {
          this.previewImageUrl = null;
          this.previewPdfUrl = null;
        }
      },
      error: err => {
        console.error("Deletion failed:", err);
        Swal.fire("Error", "File deletion failed", "error");
      },
    });
  }

  updateContentFromEditor(html: string): void {
    this.updateMultimediaContent.description = html;
  }
}
