import { Component, OnInit } from "@angular/core";
import { Aboutuscontent } from "../../Model/aboutuscontent";
import { CommanAlert } from "../../commonFunctions";
import Swal from "sweetalert2";
import { AboutusService } from "../../Services/aboutus.service";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { LanguageService } from "../../Services/language.service";
import { Aboutussection } from "../../Model/aboutussection";
import { Language } from "../../Model/language";
import { APP_CONSTANTS } from "../../constants";
import { ActivatedRoute, Router } from "@angular/router";
import { BackButtonComponent } from "../../shared/back-button/back-button.component";
import { MenuService } from "../../Services/menu.service";
import { Menu } from "../../Model/menu";
import { Location } from "@angular/common";
import { TextEditorComponent } from "../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-updateaboutus",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./updateaboutus.component.html",
  styleUrl: "./updateaboutus.component.css",
})
export class UpdateaboutusComponent implements OnInit {
  aboutUsData: any;
  language: number = 1;
  aboutList: Aboutuscontent[] = [];
  sectionList: Aboutussection[] = [];
  languageList: Language[] = [];
  searchedcontent?: Aboutuscontent;
  imageUploadError: string = "";
  previewImageUrl: string | ArrayBuffer | null = null;
  menusId: number = 10;
  menuDetails: Menu | null = null;
  formSubmitted = false;
  selectedImageFile?: File;

  constructor(
    public aboutUsService: AboutusService,
    private languageservice: LanguageService,
    private route: ActivatedRoute,
    private menuservice: MenuService,
    private location: Location,
  ) {}

  ngOnInit() {
    this.getAllLangs();
    this.language = parseInt(localStorage.getItem("language") || "1");

    this.route.queryParams.subscribe(params => {
      const contentId = params["aboutUsContentId"];
      const id = params["id"];

      if (contentId) {
        this.getAboutContentById(+contentId);
        // console.log("menuid get", +contentId);
      } else if (id) {
        this.menusId = +id;
        // console.log("menuid get", this.menusId);

        this.loadMenuDetails(this.menusId);
      }
    });

    this.aboutUsService.getAboutUsContent().subscribe({
      next: data => (this.aboutUsData = data),
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  loadMenuIdBySectionAndLanguage(): void {
    const sectionId = this.searchedcontent?.aboutUsSectionId;
    const languageId = parseInt(localStorage.getItem("language") || "1");

    if (!sectionId || !languageId) return;

    this.aboutUsService.getContentBySectionIdAndLanguageId(sectionId, languageId).subscribe({
      next: (menuId: number) => {
        this.loadMenuDetails(menuId);

        // console.log("section menuid", menuId);
      },
      error: err => {
        console.error("Failed to fetch menuId from sectionId + languageId:", err);
      },
    });
  }

  getAllLangs(): void {
    this.languageservice.getLanguages().subscribe(languages => (this.languageList = languages));
  }

  loadMenuDetails(menuId: number): void {
    this.menuservice.getMenuById(menuId).subscribe({
      next: menu => {
        this.menuDetails = menu;
        // console.log("Loaded Menu Details:", this.menuDetails);
      },
      error: err => console.error("Failed to load menu details:", err),
    });
  }

  getAboutContentById(id: number): void {
    this.aboutUsService.getAboutById(id).subscribe({
      next: (content: Aboutuscontent) => {
        this.searchedcontent = content;
        this.loadMenuIdBySectionAndLanguage(); // 🔄 Call here
      },
      error: err => {
        console.error("Failed to load content:", err);
        Swal.fire("Error", "Failed to load content", "error");
      },
    });
  }

  onLanguageChange(newLangId: number): void {
    const sectionId = this.searchedcontent?.aboutUsSectionId;
    if (!sectionId || !newLangId || isNaN(newLangId)) {
      // console.warn("Invalid section or language ID:", sectionId, newLangId);
      return;
    }
    this.aboutUsService.getContentBySectionIdAndLanguageId(sectionId, newLangId).subscribe({
      next: (menuId: number) => {
        this.menusId = menuId;
        this.searchedcontent!.languageId = newLangId;
        // Do not touch the title or content
        // console.log("Updated menuId based on selected language:", menuId);
      },
      // error: err => {
      //   console.error("Failed to fetch menuId for selected language:", err);
      // },
    });
  }

  updateAbout(form: NgForm): void {
    this.formSubmitted = true;
    if (form.invalid || !this.searchedcontent) {
      return;
    }

    this.searchedcontent.menuId = this.menusId;

    this.aboutUsService.updateAbout(this.searchedcontent).subscribe({
      next: () => {
        Swal.fire({
          title: "Success",
          text: "Content Updated Successfully!",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          form.reset();
          this.searchedcontent = undefined;
          this.location.back();
        });
      },
      error: err => {
        Swal.fire({
          title: "Error",
          text: "failed To Update the Content",
          icon: "error",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          this.location.back();
        });
      },
    });
  }

  onImageSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file || !file.type.startsWith("image/")) {
      this.imageUploadError = "Please select a valid image file.";
      return;
    }

    const reader = new FileReader();
    reader.onload = e => (this.previewImageUrl = e.target?.result || null);
    reader.readAsDataURL(file);

    const oldFileName = this.searchedcontent?.imagePath
      ? this.searchedcontent.imagePath.split("/").pop()
      : null;

    if (!oldFileName) {
      const formData = new FormData();
      formData.append("file", file);

      this.aboutUsService.uploadImage(formData).subscribe({
        next: res => {
          if (this.searchedcontent) {
            this.searchedcontent.imagePath = res.fileName;
          }
          this.imageUploadError = "";
        },
        error: err => {
          // console.error("Upload failed:", err);
          this.imageUploadError = "Image upload failed. Try again.";
        },
      });
    } else {
      // Update existing image
      this.aboutUsService.updateImage(file, oldFileName).subscribe({
        next: res => {
          if (this.searchedcontent) {
            this.searchedcontent.imagePath = res.fileName;
          }
          this.imageUploadError = "";
        },
        error: err => {
          // console.error("Image update failed:", err);
          this.imageUploadError = "Image upload failed. Try again.";
        },
      });
    }
  }

  removeImage(): void {
    if (this.searchedcontent) {
      this.searchedcontent.imagePath = undefined; // or null if your type allows it
    }

    this.previewImageUrl = "";
    this.selectedImageFile = undefined;
  }

  getImageUrl(imagePath?: string): string {
    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }

  updateContentFromEditor(html: string): void {
    if (this.searchedcontent) {
      this.searchedcontent.content = html;
    }
  }
}
