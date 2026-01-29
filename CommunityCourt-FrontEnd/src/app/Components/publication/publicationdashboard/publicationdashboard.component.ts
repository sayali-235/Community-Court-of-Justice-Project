import { Component } from "@angular/core";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { APP_CONSTANTS } from "../../../constants";
import { PublicationComponent } from "../publication/publication.component";
import { MultimediaService } from "../../../Services/multimedia.service";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { LanguageService } from "../../../Services/language.service";
import { Publication } from "../../../Model/publication/publication";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { Language } from "../../../Model/language";
import { MatTooltip } from "@angular/material/tooltip";
import { Permission } from "../../../Model/Permissions/permission";
import { PermissionService } from "../../../Services/permissions/permission.service";

@Component({
  selector: "app-publicationdashboard",
  standalone: true,
  imports: [
    AdminTableComponent,
    CommonModule,
    FormsModule,
    BackButtonComponent,
    RouterModule,
    MatTooltip,
  ],
  templateUrl: "./publicationdashboard.component.html",
  styleUrl: "./publicationdashboard.component.css",
})
export class PublicationdashboardComponent {
  id: string = "";
  deleteUrl = `${APP_CONSTANTS.apiUrls.multimedia}/deletePublication`;
  routeurl = "/law-reports";
  addrouteurl = "/admin/manage-publication/add-edit-publication";
  users: (Publication & { languageName?: string })[] = [];
  languages: Language[] = [];
  menusId: number = 1;
  permission: Permission = {};
  languageList: { id: number; name: string }[] = [];
  searchurl = "";
  headers = [
    { key: "title", label: "Title" },
    { key: "languageName", label: "Language" },
  ];

  type: string = "law_report";
  typeToTitleMap: { [key: string]: string } = {
    law_report: "Manage Law Reports",
    annual_report: "Manage Annual Reports",
    bulletin: "Manage Bulletins",
    various_documents: "Manage Various Documents",
    newsletter: "Manage Newsletters",
    other_publications: "Manage Other Publications",
  };

  typeToModuleMap: { [key: string]: string } = {
    law_report: "Law Reports",
    annual_report: "Annual Reports",
    bulletin: "Bulletin",
    various_documents: "Various Documents",
    newsletter: "News Letter",
    other_publications: "Other Publications",
  };

  pageTitle: string = "Manage Publications";

  constructor(
    private multimediaService: MultimediaService,
    private route: ActivatedRoute,
    private router: Router,
    private languageService: LanguageService,
    private permissionService: PermissionService,
  ) {}

  ngOnInit(): void {
    this.id = this.route.snapshot.queryParamMap.get("id") || "";

    // 1. Load all languages first
    this.languageService.getLanguages().subscribe(langs => {
      this.languages = langs;

      if (this.id) {
        this.menusId = Number(this.id);
        this.loadPublications();
      } else {
        console.warn("Menu ID not found in query parameters.");
      }
    });

    this.route.paramMap.subscribe(params => {
      const typeParam = params.get("type");

      if (
        typeParam &&
        (typeParam.toLowerCase() === "law_report" ||
          typeParam.toLowerCase() === "annual_report" ||
          typeParam.toLowerCase() === "bulletin" ||
          typeParam.toLowerCase() === "various_documents" ||
          typeParam.toLowerCase() === "newsletter" ||
          typeParam.toLowerCase() === "other_publications")
      ) {
        this.type = typeParam.toLowerCase();
        this.searchurl = `${APP_CONSTANTS.apiUrls.multimedia}/getAllByType?type=${this.type}`;

        this.routeurl = `${this.type}`;
        console.log({ pubtype: this.type });

        this.pageTitle = this.typeToTitleMap[this.type] || "Manage Publications";
        this.loadPublications();
      }
    });

    // Load languages once, separately
    this.languageService.getLanguages().subscribe({
      next: langs => {
        this.languageList = langs;
        console.log("Languages loaded:", langs);

        // Only load judges if the paramMap subscription hasn't triggered yet
        if (this.users.length === 0) {
          this.loadPublications();
        }
      },
      error: err => {
        console.error("Failed to load languages", err);
      },
    });
    const moduleName = this.typeToModuleMap[this.type];
    this.permissionService.getPermissionsByModuleAndRoleId(moduleName).subscribe(res => {
      this.permission = res;
    });
  }

  openInNewTab(): void {
    const urlTree = this.router.createUrlTree([this.routeurl], {
      queryParams: { id: this.menusId, guest: true },
    });
    const url = window.location.origin + this.router.serializeUrl(urlTree);
    window.open(url, "_blank");
  }

  // 👇 Removed languageId from parameters to load all content
  loadPublications(): void {
    this.multimediaService.getPublicationByType(this.type).subscribe({
      next: (contents: Publication[]) => {
        // 👇 Add language name to each item
        this.users = contents.map(item => ({
          ...item,
          // languageName: this.languages.find(l => l.id === item.languageId)?.name || "Unknown",
        }));
        console.log("Loaded users with language names:", this.users);
      },
      error: err => console.error("Failed to load About Us content:", err),
    });
  }

  navigateToAddPublication(): void {
    this.router.navigate([this.addrouteurl], {
      queryParams: { type: this.type },
    });
  }
}
