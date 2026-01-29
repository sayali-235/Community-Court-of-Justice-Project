import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { NoticeregistrationserviceService } from "../../../Services/noticeregistrationservice/noticeregistrationservice.service";
import { CommanAlert } from "../../../commonFunctions";
import { APP_CONSTANTS } from "../../../constants";
import { Noticeregistration } from "../../../Model/noticeregistration/noticeregistration";
import { TranslateModule } from "@ngx-translate/core";
import { AuthService } from "../../../Services/auth/auth.service";

@Component({
  selector: "app-noticeofregistrationpage",
  standalone: true,
  imports: [FormsModule, CommonModule, TranslateModule],
  templateUrl: "./noticeofregistrationpage.component.html",
  styleUrl: "./noticeofregistrationpage.component.css",
})
export class NoticeofregistrationpageComponent {
  noticeRegistrationData: Noticeregistration[] = [];
  language: number = 1;
  authToken: string | null = null;

  constructor(
    private noticeRegistrationService: NoticeregistrationserviceService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    this.authToken = this.authService.getToken();

    this.language = parseInt(localStorage.getItem("language") || "1");
    this.noticeRegistrationService.getAllNoticeRegistration().subscribe({
      next: data => {
        this.noticeRegistrationData = data; // 👈 Fix here
        console.log({ data: this.noticeRegistrationData });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  isPDF(filePath: string | undefined): boolean {
    return !!filePath && filePath.toLowerCase().endsWith(".pdf");
  }

  isImage(filePath: string | undefined): boolean {
    return (
      !!filePath &&
      (filePath.toLowerCase().endsWith(".jpg") ||
        filePath.toLowerCase().endsWith(".jpeg") ||
        filePath.toLowerCase().endsWith(".png") ||
        filePath.toLowerCase().endsWith(".webp") ||
        filePath.toLowerCase().endsWith(".gif") ||
        filePath?.toLowerCase().endsWith(".svg"))
    );
  }

  getImageUrl(imagePath: string | undefined): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }
}
