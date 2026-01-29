import { Component, OnInit } from "@angular/core";
import { Noticeregistration } from "../../../Model/noticeregistration/noticeregistration";
import { NoticeregistrationserviceService } from "../../../Services/noticeregistrationservice/noticeregistrationservice.service";
import { ActivatedRoute, Router } from "@angular/router";
import { FormsModule, NgForm } from "@angular/forms";
import { LanguageService } from "../../../Services/language.service";
import { CommonModule, Location } from "@angular/common";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AboutusService } from "../../../Services/aboutus.service";
import { APP_CONSTANTS } from "../../../constants";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";
import Swal from "sweetalert2";

@Component({
  selector: "app-addnoticeofregistration",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./addnoticeofregistration.component.html",
  styleUrl: "./addnoticeofregistration.component.css",
})
export class AddnoticeofregistrationComponent implements OnInit {
  // notice: Noticeregistration = new Noticeregistration();
  notice: Noticeregistration = {};
  isEditMode: boolean = false;
  submitted = false;
  fileUploadError: string = "";
  languageList: any[] = [];
  previewImageUrl: string | null = null;
  existingFileName: string = "";
  queryId: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private noticeRegistrationService: NoticeregistrationserviceService,
    private languageservice: LanguageService,
    private aboutusservice: AboutusService,
    private sanitizer: DomSanitizer,
    private router: Router,
    private location: Location,
  ) {}
  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {
      this.queryId = params.get("id"); // Now this works for both add and edit
      if (this.queryId) {
        this.isEditMode = true;
        this.loadNotice(+this.queryId); // Only runs in edit mode
      }
    });

    this.loadLanguages();
  }

  loadNotice(id: number): void {
    console.log("Fetching notice for ID:", id);
    this.noticeRegistrationService.getNoticeById(id).subscribe((res: Noticeregistration) => {
      this.notice = res;
      console.log("API Response:", res);

      if (this.notice.filePath) {
        const fileName = this.notice.filePath.split("/").pop();
        this.existingFileName = fileName ?? "Uploaded File";

        const imageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        const lowerPath = this.notice.filePath.toLowerCase();

        if (imageExtensions.some(ext => lowerPath.endsWith(ext))) {
          this.previewImageUrl = `${APP_CONSTANTS.apiBaseUrl}/${this.notice.filePath}`;
        } else {
          this.previewImageUrl = null;
        }
      }
    });
  }

  loadLanguages() {
    this.languageservice.getLanguages().subscribe(res => {
      this.languageList = res;
    });
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;

    const allowedTypes = ["image/png", "image/jpeg", "image/jpg", "image/webp", "application/pdf"];

    if (!allowedTypes.includes(file.type)) {
      this.fileUploadError = "Only images or PDF are allowed.";
      return;
    }

    const isImage = file.type.startsWith("image/");
    const oldFileName = this.notice?.filePath ? this.notice.filePath.split("/").pop() : null;

    if (oldFileName) {
      // Use update API if old file exists
      this.aboutusservice.updateImage(file, oldFileName).subscribe({
        next: res => {
          this.notice.filePath = res.fileName;
          this.existingFileName = res.fileName;
          this.fileUploadError = "";
          console.log("File updated. Path:", res.fileName);

          // Show preview if image
          if (isImage) {
            const reader = new FileReader();
            reader.onload = () => {
              this.previewImageUrl = reader.result as string;
            };
            reader.readAsDataURL(file);
          } else {
            this.previewImageUrl = null;
          }
        },
        error: err => {
          console.error("File update failed:", err);
          this.fileUploadError = "File update failed. Try again.";
        },
      });
    } else {
      // Use upload API if no old file
      const formData = new FormData();
      formData.append("file", file);

      this.aboutusservice.uploadImage(formData).subscribe({
        next: res => {
          this.notice.filePath = res.fileName;
          this.existingFileName = res.fileName;
          this.fileUploadError = "";
          console.log("File uploaded. Path:", res.fileName);

          if (isImage) {
            const reader = new FileReader();
            reader.onload = () => {
              this.previewImageUrl = reader.result as string;
            };
            reader.readAsDataURL(file);
          } else {
            this.previewImageUrl = null;
          }
        },
        error: err => {
          console.error("File upload failed:", err);
          this.fileUploadError = "File upload failed. Try again.";
        },
      });
    }
  }

  getFullFilePath(): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${this.notice.filePath}`;
  }

  getSanitizedFilePath(): SafeResourceUrl {
    return this.sanitizer.bypassSecurityTrustResourceUrl(this.getFullFilePath());
  }

  onSubmit(form: NgForm) {
    this.submitted = true;

    // Check if form is invalid
    if (form.invalid) return;

    // Check if both content and filePath are empty
    const isContentEmpty = !this.notice.content || this.notice.content.trim() === "";
    const isFilePathEmpty = !this.notice.filePath || this.notice.filePath.trim() === "";

    if (isContentEmpty && isFilePathEmpty) {
      return;
    }

    if (this.isEditMode) {
      this.noticeRegistrationService.updateNotice(this.notice).subscribe(() => {
        Swal.fire({
          icon: "success",
          title: "Success",
          text: "Notice updated successfully",
          timer: 3000,
          timerProgressBar: false,
          showConfirmButton: false,
        }).then(() => {
          this.router.navigate(["/admin/manage-noticeregistration/noticeregistrationdashboard"], {
            queryParams: { id: this.queryId },
          });
        });
      });
    } else {
      this.noticeRegistrationService.addNotice(this.notice).subscribe(() => {
        Swal.fire({
          icon: "success",
          title: "Success",
          text: "Notice added successfully",
          timer: 3000,
          timerProgressBar: false,
          showConfirmButton: false,
        }).then(() => {
          this.location.back();
        });
      });
    }
  }

  updateContentFromEditor(html: string): void {
    this.notice.content = html;
  }
}
