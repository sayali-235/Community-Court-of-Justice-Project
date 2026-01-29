import { Component, OnInit } from "@angular/core";
import { ActivatedRoute } from "@angular/router";
import { Judge } from "../../../../Model/structureofcourt/judge";
import { JudgeService } from "../../../../Services/judge.service";
import { AuthService } from "../../../../Services/auth/auth.service";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { FormsModule } from "@angular/forms";
import { APP_CONSTANTS } from "../../../../constants";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-judgepage",
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, TranslateModule],
  templateUrl: "./judgepage.component.html",
  styleUrl: "./judgepage.component.css",
})
export class JudgepageComponent implements OnInit {
  judgeList: Judge[] = [];
  authToken: string | null = null;
  judgeType: string = "Current";
  pageHeading: string = "";
  languageId: number = 1;
  constructor(
    private jugeService: JudgeService,
    private authService: AuthService,
    private route: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    this.authToken = this.authService.getToken();
    const stored = localStorage.getItem("language");
    this.languageId = stored ? +stored : 1;
    this.route.paramMap.subscribe(params => {
      const type = params.get("type");
      if (type && (type.toLowerCase() === "current" || type.toLowerCase() === "former")) {
        this.judgeType = type.charAt(0).toUpperCase() + type.slice(1).toLowerCase();
        this.pageHeading = this.judgeType === "Current" ? "Current Judges" : "Former Judges";
        this.loadJudges();
      }
    });
  }

  loadJudges(): void {
    this.jugeService.getJudgeByJugeType(this.judgeType).subscribe({
      next: data => {
        this.judgeList = data.filter(j => j.languageId === this.languageId);
      },
      error: err => {
        console.error("Error loading judges", err);
      },
    });
  }

  getImageUrl(imagePath: string | undefined): string {
    return imagePath ? `${APP_CONSTANTS.apiBaseUrl}/${imagePath}` : "";
  }
}
