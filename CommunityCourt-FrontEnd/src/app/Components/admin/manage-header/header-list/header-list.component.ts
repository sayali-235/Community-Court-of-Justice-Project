import { Component } from "@angular/core";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../../common/admin-table/admin-table/admin-table.component";
import { HeaderService } from "../../../../Services/header/header.service";
import { CommanAlert } from "../../../../commonFunctions";
import { APP_CONSTANTS } from "../../../../constants";
import { RouterModule } from "@angular/router";
import { MatTooltip } from "@angular/material/tooltip";

@Component({
  selector: "app-header-list",
  standalone: true,
  imports: [BackButtonComponent, AdminTableComponent, RouterModule, MatTooltip],
  templateUrl: "./header-list.component.html",
  styleUrl: "./header-list.component.css",
})
export class HeaderListComponent {
  constructor(private headerService: HeaderService) {}

  headers = [
    { key: "courtInfo", label: "Title" },
    { key: "language.name", label: "Language" },
  ];

  headerData: {
    courtInfoId: number;
    logoPath: string;
    languageId: number;
    courtInfo: string;
    language: string;
  }[] = [
    {
      courtInfoId: 0,
      logoPath: "",
      languageId: 0,
      courtInfo: "",
      language: "",
    },
  ];

  headerDeleteAPI = APP_CONSTANTS.apiUrls.deleteHeader;
  headerSearchAPI = APP_CONSTANTS.apiUrls.getHeaderUrl;

  ngOnInit(): void {
    this.getHeaders();
  }

  getHeaders() {
    this.headerService.getHeader().subscribe({
      next: response => {
        console.log({ headerResponse: response });
        this.headerData = response;
        let languages = ["English", "French", "Portuguese"];
        // this.headerData.map((header, index) => {
        //   this.headerData[index].language = languages[header.languageId - 1];
        // });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }
}
