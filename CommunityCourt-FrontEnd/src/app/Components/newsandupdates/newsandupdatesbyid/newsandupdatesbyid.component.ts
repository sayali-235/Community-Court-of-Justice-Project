import { Component, OnInit } from "@angular/core";
import { ActivatedRoute } from "@angular/router";
import { NewsService } from "../../../Services/newsandupdates/news.service";
import { RouterModule } from "@angular/router";
import { CommonModule } from "@angular/common";
import { APP_CONSTANTS } from "../../../constants";
@Component({
  selector: "app-newsandupdatesbyid",
  standalone: true,
  imports: [RouterModule, CommonModule],
  templateUrl: "./newsandupdatesbyid.component.html",
  styleUrl: "./newsandupdatesbyid.component.css",
})
export class NewsandupdatesbyidComponent implements OnInit {
  authToken: string | null = null;
  baseUrl = APP_CONSTANTS.apiBaseUrl;
  item: any;
  constructor(
    private route: ActivatedRoute,
    private newsService: NewsService,
  ) {}

  ngOnInit(): void {
    this.authToken = localStorage.getItem("authToken");
    const id = this.route.snapshot.paramMap.get("id");
    if (id) {
      this.newsService.getNewsById(id).subscribe(news => {
        this.item = news;
        console.log("News Item:", this.item);
      });
    }
  }
  getImageUrl(imagePath: string): string {
    const cleanBaseUrl = this.baseUrl.endsWith("/") ? this.baseUrl.slice(0, -1) : this.baseUrl;
    const cleanImagePath = imagePath.startsWith("/") ? imagePath.slice(1) : imagePath;
    return `${cleanBaseUrl}/${cleanImagePath}`;
  }
}
