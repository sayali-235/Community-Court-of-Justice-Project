import { Component, OnInit } from "@angular/core";
import { AboutusService } from "../../Services/aboutus.service";
import { Aboutuscontent } from "../../Model/aboutuscontent";
import { CommonModule } from "@angular/common";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { Aboutussection } from "../../Model/aboutussection";
import { Language } from "../../Model/language";
import { LanguageService } from "../../Services/language.service";
import { CommanAlert } from "../../commonFunctions";
import { APP_CONSTANTS } from "../../constants";
import { ActivatedRoute } from "@angular/router";

@Component({
  selector: "app-deleteaboutuscontent",
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: "./deleteaboutuscontent.component.html",
  styleUrls: ["./deleteaboutuscontent.component.css"],
})
export class DeleteaboutuscontentComponent implements OnInit {
  aboutUsData: any;
  sectionList: Aboutussection[] = [];
  languageList: Language[] = [];
  searchId: number = 0;
  searchedcontent?: Aboutuscontent;
  language: number = 1;

  constructor(
    public aboutUsService: AboutusService,
    private languageservice: LanguageService,
    private route: ActivatedRoute,
  ) {}

  ngOnInit() {
    this.getAllLangs();
    this.getAllSections();
    this.language = parseInt(localStorage.getItem("language") || "1");

    // Fetch content directly from query param
    this.route.queryParams.subscribe(params => {
      const id = params["aboutUsContentId"];
      if (id) {
        this.getAboutContentById(+id); // '+' converts to number
      }
    });

    this.language = parseInt(localStorage.getItem("language") || "1");
    this.aboutUsService.getAboutUsContent().subscribe({
      next: data => {
        this.aboutUsData = data;
        console.log({ ata: this.aboutUsData });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  getAllSections(): void {
    this.aboutUsService.getSections().subscribe(sections => {
      this.sectionList = sections;
    });
  }

  getAllLangs(): void {
    this.languageservice.getLanguages().subscribe(languages => {
      this.languageList = languages;
    });
  }

  deleteAboutUsContent(deleteAboutForm: NgForm): void {
    if (!this.searchedcontent) {
      Swal.fire("Error", "No Titile selected for Delete!", "error");
      return;
    }

    this.aboutUsService.deleteAboutUsContent(this.searchId).subscribe(
      res => {
        Swal.fire("Success", "Deleted Successfully!", "success");
        deleteAboutForm.reset();
        this.searchedcontent = undefined;
      },
      error => {
        Swal.fire("Error", "Failed!", "error");
        console.error("Deletion failed:", error);
      },
    );
  }

  getAboutContentById(id: number): void {
    this.aboutUsService.getAboutById(id).subscribe({
      next: (category: Aboutuscontent) => {
        this.searchedcontent = category;
        console.log("Loaded content:", this.searchedcontent);
      },
      error: err => {
        console.error("Failed to load content:", err);
        Swal.fire("Error", "Failed to load content", "error");
      },
    });
  }

  getImageUrl(imagePath?: string): string {
    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }
}
