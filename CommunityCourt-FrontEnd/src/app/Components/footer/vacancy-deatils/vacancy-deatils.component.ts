import { Component, OnInit } from "@angular/core";
import { Vacancies } from "../../../Model/footer/vacancies/vacancies";
import { FooterService } from "../../../Services/footer/footer.service";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { APP_CONSTANTS } from "../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";

@Component({
  selector: "app-vacancy-deatils",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: "./vacancy-deatils.component.html",
  styleUrl: "./vacancy-deatils.component.css",
})
export class VacancyDeatilsComponent implements OnInit {
  vacanciesId: string = "";
  vacanciesData?: Vacancies;

  constructor(
    private route: ActivatedRoute,
    private footerService: FooterService,
  ) {}

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get("id");
    if (idParam) {
      this.vacanciesId = idParam;
      this.voadVacanciesDetail();
    }
  }

  voadVacanciesDetail(): void {
    this.footerService.getFooterDataById("vacancies", this.vacanciesId).subscribe({
      next: data => (this.vacanciesData = data),
      error: err => console.error("Error loading vacancies details", err),
    });
  }

  getImageUrl(imagePath: string | undefined): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }
}
