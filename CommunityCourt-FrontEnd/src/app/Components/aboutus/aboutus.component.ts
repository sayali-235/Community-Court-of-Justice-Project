import { Component } from "@angular/core";
import { AboutusService } from "../../Services/aboutus.service";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { CommanAlert } from "../../commonFunctions";
import { APP_CONSTANTS } from "../../constants";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-aboutus",
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
  templateUrl: "./aboutus.component.html",
  styleUrl: "./aboutus.component.css",
})
export class AboutusComponent {
  aboutUsData: any;
  language: number = 1;

  constructor(private aboutUsService: AboutusService) {}

  ngOnInit(): void {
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

  getImageUrl(imagePath: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }
}
