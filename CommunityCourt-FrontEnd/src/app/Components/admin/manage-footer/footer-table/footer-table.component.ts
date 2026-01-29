import { Component, inject, OnInit } from "@angular/core";
import { ActivatedRoute, Router, RouterModule } from "@angular/router";
import { FooterService } from "../../../../Services/footer/footer.service";
import { Observable } from "rxjs";
import { Contactinfo } from "../../../../Model/footer/contactinfo/contactinfo";
import { CommanAlert } from "../../../../commonFunctions";
import { APP_CONSTANTS } from "../../../../constants";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { CommonModule } from "@angular/common";
import { LanguageService } from "../../../../Services/language.service";
import { Legal } from "../../../../Model/footer/legal/legal";
import { QuickLink } from "../../../../Model/footer/quick-link/quick-info";

@Component({
  selector: "app-footer-table",
  standalone: true,
  imports: [BackButtonComponent, AdminTableComponent, CommonModule, RouterModule],
  templateUrl: "./footer-table.component.html",
  styleUrl: "./footer-table.component.css",
})
export class FooterTableComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly footerService = inject(FooterService);
  private readonly languageService = inject(LanguageService);

  footerTypeList = [
    "contact-information",
    "opportunities",
    "vacancies",
    "invitations-to-tenders",
    "quick-links",
    "legal",
  ];
  footerType: string = "";
  footerData: Contactinfo[] | Legal[] | QuickLink[] = [];
  languages: any[] = [];
  editLink: string = "/admin/manage-footer/edit";
  idKey: string = "";

  headers = [{ key: "title", label: "Title" }];

  // footerDeleteAPI = APP_CONSTANTS.apiUrls.deleteHeader;
  footerDeleteAPI = APP_CONSTANTS.apiUrls.footer;
  footerSearchAPI = APP_CONSTANTS.apiUrls.footer;

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const footerTypeParam = params.get("type") || "";
      console.log({ footerTypeParam });
      if (!this.footerTypeList.includes(footerTypeParam)) {
        this.router.navigate(["/"]);
        return;
      }
      this.footerType = footerTypeParam;
      this.editLink += "/" + this.footerType;
      let apiType = "";
      if (this.footerType === "contact-information") {
        apiType = "GetAllContactInfo";
        this.idKey = "contactInfoId";
        this.footerDeleteAPI += `/DeleteContactInfo`;
        this.headers = [
          { key: "title", label: "Title" },
          // { key: "address", label: "address" },
          // { key: "email", label: "Email" },
          // { key: "websiteLink", label: "Link" },
          { key: "language.name", label: "Language" },
        ];
      }
      if (this.footerType === "vacancies") {
        apiType = "GetAllVacancy";
        this.idKey = "vacancyId";
        this.footerDeleteAPI += `/DeleteVacancy`;
        this.headers = [
          { key: "title", label: "Title" },
          { key: "language.name", label: "Language" },
        ];
      }
      if (this.footerType === "invitations-to-tenders") {
        apiType = "GetAllTenders";
        this.idKey = "tenderId";
        this.footerDeleteAPI += `/DeleteTender`;
        this.headers = [
          { key: "title", label: "Title" },
          // { key: "address", label: "address" },
          // { key: "details", label: "Details" },
          // { key: "websiteLink", label: "Link" },
          { key: "language.name", label: "Language" },
        ];
      }
      if (this.footerType === "quick-links") {
        apiType = "getAllQuickLinks";
        this.idKey = "quickLinkId";
        this.footerDeleteAPI += `/deleteQuickLink`;
        this.headers = [
          { key: "title", label: "Title" },
          // { key: "url", label: "URL" },
          { key: "language.name", label: "Language" },
        ];
      }
      if (this.footerType === "legal") {
        apiType = "GetAllLegal";
        this.idKey = "legalId";
        this.footerDeleteAPI += `/DeleteLegal`;
        this.headers = [
          { key: "title", label: "Title" },
          // { key: "url", label: "URL" },
          { key: "language.name", label: "Language" },
        ];
      }

      if (apiType !== "") {
        this.footerSearchAPI += `/${apiType}`;
        this.footerService.getAdminFooterList(apiType).subscribe({
          next: data => {
            console.log({ data });
            this.footerData = data;
            this.languageService.getLanguages().subscribe({
              next: languages => {
                this.languages = languages;
                this.languages.map(lang => {
                  this.footerData.map(footerDataItem => {
                    if (footerDataItem.languageId === lang.id) {
                      footerDataItem.language = lang;
                    }
                  });
                });
              },
              error: error => {
                CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
                console.error(error);
              },
            });
          },
          error: error => {
            CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
            console.error(error);
          },
        });
      }
    });
  }
}
