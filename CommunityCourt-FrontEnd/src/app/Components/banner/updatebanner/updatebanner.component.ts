import { Component, OnInit } from "@angular/core";
import { Language } from "../../../Model/language";
import { ActivatedRoute, Router } from "@angular/router";
import { BannerService } from "../../../Services/homepage/banner.service";
import { LanguageService } from "../../../Services/language.service";
import { Banner } from "../../../Model/banner";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import Swal from "sweetalert2";
import { APP_CONSTANTS } from "../../../constants";

@Component({
  selector: "app-updatebanner",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent],
  templateUrl: "./updatebanner.component.html",
  styleUrl: "./updatebanner.component.css",
})
export class UpdatebannerComponent implements OnInit {
  updateBanners: Banner | null = null;
  languageList: Language[] = [];
  uploadError: string = "";
  previewImageUrl: string | ArrayBuffer | null = null;
  formSubmitted = false;
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  selectedImageFile?: File;
  constructor(
    private route: ActivatedRoute,
    private bannerService: BannerService,
    private router: Router,
    private languageService: LanguageService,
  ) {}

  ngOnInit(): void {
    const bannerId = this.route.snapshot.queryParamMap.get("bannerId");
    if (bannerId) {
      this.loadBannerById(parseInt(bannerId));
    }

    this.getAllLanguages();
  }

  loadBannerById(id: number): void {
    this.bannerService.getBannerById(id).subscribe({
      next: data => {
        this.updateBanners = { ...data, bannerId: id };
        if (data.imagePath) {
          this.previewImageUrl = this.getImageUrl(data.imagePath);
        }
      },
      error: err => {
        console.error("Error loading Banner:", err);
        Swal.fire("Error", "Could not load Banner.", "error");
      },
    });
  }

  getAllLanguages(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  updateBanner(form: NgForm): void {
    this.formSubmitted = true;

    if (form.invalid || !this.updateBanners) return;

    this.bannerService.updateBanner(this.updateBanners).subscribe(
      res => {
        Swal.fire({
          title: "Success",
          text: "Banner Updated Successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        }).then(() => {
          form.reset();
          this.router.navigate(["/admin/manage-banner/bannerdashboard"]);
        });
      },
      error => {
        Swal.fire({
          title: "Error",
          text: "Failed to Update Banner",
          icon: "error",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        });
      },
    );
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

    const oldFileName = this.updateBanners?.imagePath
      ? this.updateBanners.imagePath.split("/").pop()
      : null;

    // If there's no old file name, use the upload API
    if (!oldFileName) {
      const formData = new FormData();
      formData.append("file", file);

      this.bannerService.uploadImage(formData).subscribe({
        next: res => {
          if (this.updateBanners) {
            this.updateBanners.imagePath = res.fileName;
          }
          this.uploadError = "";
        },
        error: err => {
          console.error("Upload failed:", err);
          this.uploadError = "Image upload failed. Try again.";
        },
      });
    } else {
      // Update existing image
      this.bannerService.updateImage(file, oldFileName).subscribe({
        next: res => {
          if (this.updateBanners) {
            this.updateBanners.imagePath = res.fileName;
          }
          this.uploadError = "";
        },
        error: err => {
          console.error("Image update failed:", err);
          this.uploadError = "Image upload failed. Try again.";
        },
      });
    }
  }
  getImageUrl(imagePath?: string): string {
    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }
}
