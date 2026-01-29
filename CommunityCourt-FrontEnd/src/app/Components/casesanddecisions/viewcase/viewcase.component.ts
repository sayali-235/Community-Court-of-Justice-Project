import { Component, OnInit } from "@angular/core";
import { RouterModule } from "@angular/router";
import { ActivatedRoute } from "@angular/router";
import { CaseService } from "../../../Services/case/case.service";
@Component({
  selector: "app-viewcase",
  standalone: true,
  imports: [RouterModule],
  templateUrl: "./viewcase.component.html",
  styleUrl: "./viewcase.component.css",
})
export class ViewcaseComponent implements OnInit {
  authToken: string | null = null;
  caseId: number | null = null;
  caseItem: any;

  constructor(
    private route: ActivatedRoute,
    private caseService: CaseService,
  ) {}
  ngOnInit(): void {
    this.authToken = localStorage.getItem("authToken");

    this.route.queryParamMap.subscribe(params => {
      const id = params.get("id");
      if (id) {
        this.caseId = +id;
        this.caseService.getCaseById(this.caseId).subscribe({
          next: data => {
            this.caseItem = data;
            console.log("Case Item:", this.caseItem);
          },
          error: err => {
            console.error("Failed to fetch case:", err);
          },
        });
      } else {
        console.warn("No 'id' query param found.");
      }
    });
  }
}
