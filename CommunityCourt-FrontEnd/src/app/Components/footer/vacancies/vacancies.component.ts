import { Component, OnInit } from "@angular/core";
import { APP_CONSTANTS } from "../../../constants";
import { AuthService } from "../../../Services/auth/auth.service";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { Vacancies } from "../../../Model/footer/vacancies/vacancies";
import { FooterService } from "../../../Services/footer/footer.service";

@Component({
  selector: "app-vacancies",
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: "./vacancies.component.html",
  styleUrl: "./vacancies.component.css",
})
export class VacanciesComponent implements OnInit {
  authToken: string | null = null;
  languageId: number = 1;
  vacanciesData: Vacancies[] = [];

  constructor(
    private authService: AuthService,
    private footerService: FooterService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    this.authToken = this.authService.getToken();

    const stored = localStorage.getItem("language");
    this.languageId = stored ? +stored : 1;

    this.footerService.getAdminFooterList("GetAllVacancy").subscribe({
      next: respose => {
        this.vacanciesData = respose;
      },
    });
  }

  getImageUrl(imagePath: string | undefined): string {
    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }
}
