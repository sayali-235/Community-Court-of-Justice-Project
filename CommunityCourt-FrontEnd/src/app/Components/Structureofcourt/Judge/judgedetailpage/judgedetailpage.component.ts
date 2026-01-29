import { Component, OnInit } from "@angular/core";
import { Judge } from "../../../../Model/structureofcourt/judge";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { JudgeService } from "../../../../Services/judge.service";
import { APP_CONSTANTS } from "../../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";

@Component({
  selector: "app-judgedetailpage",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: "./judgedetailpage.component.html",
  styleUrl: "./judgedetailpage.component.css",
})
export class JudgedetailpageComponent implements OnInit {
  judgeId: number = 0;
  judgeData?: Judge;

  constructor(
    private route: ActivatedRoute,
    private judgeService: JudgeService,
  ) {}

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get("id");
    if (idParam) {
      this.judgeId = +idParam;
      this.loadJudgeDetail();
    }
  }

  loadJudgeDetail(): void {
    this.judgeService.getJudgeById(this.judgeId).subscribe({
      next: data => (this.judgeData = data),
      error: err => console.error("Error loading judge details", err),
    });
  }

  getImageUrl(imagePath: string | undefined): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }
}
