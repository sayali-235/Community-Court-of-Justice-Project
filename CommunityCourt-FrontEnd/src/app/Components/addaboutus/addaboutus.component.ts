import { Component, OnInit } from "@angular/core";
import { AboutusService } from "../../Services/aboutus.service";
import { Aboutuscontent } from "../../Model/aboutuscontent";
import { Aboutussection } from "../../Model/aboutussection";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { LanguageService } from "../../Services/language.service";
import { Language } from "../../Model/language";
import { ActivatedRoute, Router } from "@angular/router";
import { MenuService } from "../../Services/menu.service";
import { Menu } from "../../Model/menu";
import Swal from "sweetalert2";
import { BackButtonComponent } from "../../shared/back-button/back-button.component";
import { TextEditorComponent } from "../../shared/text-editor/text-editor.component";
import { Location } from "@angular/common";
import { APP_CONSTANTS } from "../../constants";

@Component({
  selector: "app-addaboutus",
  standalone: true,
  imports: [FormsModule, CommonModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./addaboutus.component.html",
  styleUrls: ["./addaboutus.component.css"],
})
export class AddaboutusComponent implements OnInit {
  aboutus?: Aboutuscontent[] = [];
  sectionList: Aboutussection[] = [];
  languageList: Language[] = [];
  newcontent: Aboutuscontent = new Aboutuscontent();
  imageUploadError: string = "";
  menuDetails: Menu | null = null;
  menusId: number = 10;
  submitted = false;
  selectedLanguageId?: number;
  imagePreviewUrl: string | null = null;
  englishMenuTitle: string = "";

  constructor(
    private aboutusservice: AboutusService,
    private languageservice: LanguageService,
    private route: ActivatedRoute,
    private menuservice: MenuService,
    private router: Router, //  Inject Router
    private location: Location,
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.queryParamMap.get("id");

    if (id) {
      this.menusId = +id;
      this.loadMenuDetails(this.menusId);
    } else {
      // console.warn("Menu ID not found in query parameters. Using default menuId:", this.menusId);
      this.loadMenuDetails(this.menusId);
    }

    this.loadEnglishMenuTitle(this.menusId);
    this.languageservice.getLanguages().subscribe(languages => {
      this.languageList = languages;
    });
  }

  loadEnglishMenuTitle(menuId: number): void {
    this.menuservice.getMenuById(menuId).subscribe({
      next: menu => {
        this.englishMenuTitle = menu?.title ?? "";
      },
      error: err => {
        // console.error("Failed to load English menu title:", err);
      },
    });
  }

  onLanguageChange(): void {
    if (this.selectedLanguageId !== undefined) {
      this.newcontent.languageId = this.selectedLanguageId; // 🔥 This line is required
      this.getSectionIdByMenuId(this.menusId);
    }
  }

  getSectionIdByMenuId(menuId: number): void {
    this.aboutusservice.getAboutUsContentByMenusId(menuId).subscribe({
      next: contents => {
        if (contents && contents.length > 0) {
          const firstSectionId = contents[0].aboutUsSectionId;
          // console.log("Section ID:", firstSectionId);

          if (firstSectionId && this.selectedLanguageId !== undefined) {
            this.newcontent.aboutUsSectionId = firstSectionId;
            this.getMenuIdFromSectionAndLanguage(firstSectionId, this.selectedLanguageId); // → Step 3
          }
        } else {
          // console.warn("No contents found for menuId:", menuId);
        }
      },
      // error: err => console.error("Failed to get sectionId:", err),
    });
  }

  getMenuIdFromSectionAndLanguage(sectionId: number, languageId: number): void {
    this.aboutusservice.getContentBySectionIdAndLanguageId(sectionId, languageId).subscribe({
      next: menuId => {
        // console.log("Menu ID from content:", menuId);
        this.loadMenuDetails(menuId);
      },
      // error: err =>
      // console.error("Failed to get menu ID:", err),
    });
  }

  loadMenuDetails(menuId: number): void {
    this.menuservice.getMenuById(menuId).subscribe({
      next: menu => {
        this.menuDetails = menu;
        // console.log("Menu details:", this.menuDetails);
      },
      error: err => {
        // console.error("Failed to load menu details:", err);
      },
    });
  }

  addAboutUs(addForm: NgForm): void {
    this.submitted = true;

    if (addForm.invalid) return;

    this.newcontent.menuId = this.menuDetails?.menuId;
    // console.log("menuid", this.menuDetails?.menuId);

    this.aboutusservice.addAboutUsContent(this.newcontent).subscribe({
      next: res => {
        this.aboutus?.push(res);
        addForm.resetForm();
        this.imagePreviewUrl = null;

        this.submitted = false;

        Swal.fire({
          title: "Success!",
          text: "About Us content added successfully.",
          icon: "success",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          this.location.back();
        });
      },
      error: err => {
        // console.error("Failed to Add About Us content:", err);

        Swal.fire({
          title: "Error!",
          text: "Failed to add About Us content. Please try again.",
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

    if (file && file.type.startsWith("image/")) {
      const formData = new FormData();
      formData.append("file", file);

      // 🔥 Create image preview
      this.imagePreviewUrl = URL.createObjectURL(file);

      this.aboutusservice.uploadImage(formData).subscribe({
        next: res => {
          this.newcontent.imagePath = res.fileName;
          this.imageUploadError = "";
          // console.log("Image uploaded. Path:", res.fileName);
        },
        error: err => {
          // console.error("Upload failed:", err);
          this.imageUploadError = "Image upload failed. Try again.";
          this.imagePreviewUrl = null; // Clear preview on failure
        },
      });
    } else {
      this.imageUploadError = "Please select a valid image file.";
      this.imagePreviewUrl = null;
    }
  }

  goBack(): void {
    this.router.navigate(["/aboutusdashboard"], {
      queryParams: { id: this.menusId },
    });
  }

  updateContentFromEditor(html: string): void {
    this.newcontent.content = html;
  }
}
