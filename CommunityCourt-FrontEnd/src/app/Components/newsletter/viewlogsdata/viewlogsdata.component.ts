import { Component } from "@angular/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { Newsletterlogging } from "../../../Model/newsletterlogging/newsletterlogging";
import { ActivatedRoute, Router } from "@angular/router";
import { NewsletterloggingService } from "../../../Services/newsletterlogging/newsletterlogging.service";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { NewsService } from "../../../Services/newsandupdates/news.service";

@Component({
  selector: "app-viewlogsdata",
  standalone: true,
  imports: [BackButtonComponent, FormsModule, CommonModule],
  templateUrl: "./viewlogsdata.component.html",
  styleUrl: "./viewlogsdata.component.css",
})
export class ViewlogsdataComponent {
  searchedcontent: any | null = null;
  isLoading: boolean = false;
  isNotFound: boolean = false;
  menuOpen = false;
  messageId?: string | null | undefined;
  newsletterlogging: Newsletterlogging[] = [];
  newsandupdates: any[] = [];

  constructor(
    private route: ActivatedRoute,
    private newsletterloggingService: NewsletterloggingService,
    private router: Router,
    private newsandupdatesservice: NewsService,
  ) {}

  ngOnInit(): void {
    this.getAllLogs();
    this.getAllNews();

    this.route.queryParamMap.subscribe(params => {
      this.messageId = params.get("id");

      if (this.messageId) {
        this.fetchMessageById(this.messageId);
      }
    });
  }

  private fetchMessageById(id: string): void {
    this.isLoading = true;
    this.isNotFound = false;
    this.searchedcontent = null;

    this.newsletterloggingService.getLogById(id).subscribe({
      next: data => {
        this.isLoading = false;
        if (data) {
          this.searchedcontent = data;
          console.log(this.searchedcontent);
        } else {
          this.isNotFound = true;
        }
      },
      error: () => {
        this.isLoading = false;
        this.isNotFound = true;
      },
    });
  }

  getAllLogs(): void {
    this.newsletterloggingService.getAllLogs().subscribe((logs: Newsletterlogging[]) => {
      this.newsletterlogging = logs.map(log => ({
        ...log,
      }));
      console.log(this.newsletterlogging);
    });
  }

  getAllNews(): void {
    this.newsandupdatesservice.getAllNews().subscribe((news: any[]) => {
      this.newsandupdates = news;
      console.log(this.newsandupdates);
    });
  }
}
