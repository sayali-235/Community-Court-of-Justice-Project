import { Component, OnInit } from "@angular/core";
import { Banner } from "../../../Model/banner";
import { ActivatedRoute, Router } from "@angular/router";
import { BannerService } from "../../../Services/homepage/banner.service";
import { FormsModule, NgForm } from "@angular/forms";
import { CommanAlert } from "../../../commonFunctions";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { LanguageService } from "../../../Services/language.service";
import { Language } from "../../../Model/language";
import Swal from "sweetalert2";

@Component({
  selector: "app-addbanner",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent],
  templateUrl: "./addbanner.component.html",
  styleUrl: "./addbanner.component.css",
})
export class AddbannerComponent implements OnInit {
  newBanner: Banner = new Banner();
  languageList: Language[] = [];
  selectedImageFile?: File;
  imageError: string = "";
  submitted: boolean = false;
  previewImageUrl: string | ArrayBuffer | null = null;

  constructor(
    private router: Router,
    private languageService: LanguageService,
    private bannerService: BannerService,
  ) {}

  ngOnInit(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;
    });
  }

  addBanner(form: NgForm): void {
    if (form.valid) {
      this.submitted = true;

      this.bannerService.addBanner(this.newBanner).subscribe(
        res => {
          Swal.fire({
            title: "Success",
            text: "Bannner Added Successfully!",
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
            text: "Failed to Add Banner",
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
    this.router.navigate(["/admin/manage-banner/bannerdashboard"]);
  }
  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file && file.type.startsWith("image/")) {
      this.selectedImageFile = file;

      // Preview the image
      const reader = new FileReader();
      reader.onload = () => {
        this.previewImageUrl = reader.result;
      };
      reader.readAsDataURL(file);

      // Upload to server
      const formData = new FormData();
      formData.append("file", file);
      this.bannerService.uploadImage(formData).subscribe({
        next: res => {
          this.newBanner.imagePath = res.fileName;
          this.imageError = "";
        },
        error: err => {
          console.error("Banner image upload failed", err);
          this.imageError = "Failed to upload image.";
        },
      });
    } else {
      this.imageError = "Please select a valid image file.";
    }
  }
}
