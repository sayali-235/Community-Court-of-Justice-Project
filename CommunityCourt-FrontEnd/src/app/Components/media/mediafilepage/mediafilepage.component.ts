import { CommonModule } from "@angular/common";
import { Component, ElementRef, ViewChild } from "@angular/core";
import { ActivatedRoute } from "@angular/router";
import { APP_CONSTANTS } from "../../../constants";
import { MultimediaService } from "../../../Services/homepage/multimedia.service";
import { Multimedia } from "../../../Model/multimedia";
import { FormsModule } from "@angular/forms";
import { MatTooltip } from "@angular/material/tooltip";

@Component({
  selector: "app-mediafilepage",
  standalone: true,
  imports: [CommonModule, FormsModule, MatTooltip],
  templateUrl: "./mediafilepage.component.html",
  styleUrl: "./mediafilepage.component.css",
})
export class MediafilepageComponent {
  @ViewChild("imageSection") imageSection!: ElementRef;
  @ViewChild("audioSection") audioSection!: ElementRef;
  @ViewChild("videoSection") videoSection!: ElementRef;

  selectedTab: "images" | "audio" | "videos" = "images";
  eventTitle: string = "";
  eventDescription: string = "";
  bannerImage: string = "";
  isTabManuallyChanged = false;
  isInitialRenderDone = false;
  emailError: string = "";
  downloadSuccess: boolean = false;
  isDownloading = false;

  mediaContent = { images: [] as string[], audio: [] as string[], videos: [] as string[] };
  Events: Multimedia[] = [];

  enlargedImageUrl: string = "";
  downloadUrl: string = "";
  downloadEmail: string = "";

  constructor(
    private route: ActivatedRoute,
    private mediaService: MultimediaService,
  ) {}

  ngOnInit(): void {
    this.isTabManuallyChanged = false;
    this.mediaService.getMultimedia().subscribe(res => {
      this.Events = res;
    });
    this.route.paramMap.subscribe(params => {
      const title = params.get("title");
      if (title) {
        this.eventTitle = decodeURIComponent(title);
        this.loadMediaForTitle(this.eventTitle);
      }
      window.scrollTo({ top: 0 });
    });
    setTimeout(() => {
      this.isInitialRenderDone = true;
    }, 500);
  }

  loadMediaForTitle(title: string) {
    this.mediaService.getMultimedia().subscribe(res => {
      const filtered = res.filter(item => item.title === title);
      console.log("filtered data", filtered);

      this.eventDescription = filtered[0]?.description || "";
      this.mediaContent = { images: [], audio: [], videos: [] };
      this.bannerImage = "";

      filtered.forEach(item => {
        if (!item.filePath) return;
        const ext = item.filePath.split(".").pop()?.toLowerCase();
        const fullPath = `${APP_CONSTANTS.apiBaseUrl}/${item.filePath}`;
        console.log("fullpath", fullPath);

        if (!ext) return;
        if (["png", "jpg", "jpeg", "gif", "svg", "jfif"].includes(ext)) {
          this.mediaContent.images.push(fullPath);
          if (!this.bannerImage) this.bannerImage = fullPath;
        } else if (["mp3", "wav", "ogg"].includes(ext)) {
          this.mediaContent.audio.push(fullPath);
        } else if (["mp4", "mov", "avi", "webm"].includes(ext)) {
          this.mediaContent.videos.push(fullPath);
        }
      });
    });
  }

  selectTab(tab: "images" | "audio" | "videos") {
    this.selectedTab = tab;
    if (!this.isTabManuallyChanged) {
      this.isTabManuallyChanged = true;
      return;
    }
    setTimeout(() => {
      let target: ElementRef | null = null;
      if (tab === "images") target = this.imageSection;
      if (tab === "audio") target = this.audioSection;
      if (tab === "videos") target = this.videoSection;
      if (target) {
        const yOffset = -200;
        const y = target.nativeElement.getBoundingClientRect().top + window.pageYOffset + yOffset;
        window.scrollTo({ top: y, behavior: "smooth" });
      }
    }, 100);
  }

  openImageModal(imgUrl: string) {
    this.enlargedImageUrl = imgUrl;
    (window as any).bootstrap.Modal.getOrCreateInstance(
      document.getElementById("imageModal"),
    ).show();
  }

  openDownloadModal(fileUrl: string) {
    this.downloadUrl = fileUrl;
    this.downloadEmail = "";
    (window as any).bootstrap.Modal.getOrCreateInstance(
      document.getElementById("downloadModal"),
    ).show();
  }

  confirmDownload() {
    if (!this.downloadEmail || !this.isValidEmail(this.downloadEmail)) {
      this.emailError = "Please enter a valid email ID!";
      return;
    }

    this.emailError = "";
    this.downloadSuccess = true;
    this.isDownloading = true;

    const existingPath = this.downloadUrl.replace(`${APP_CONSTANTS.apiBaseUrl}/`, "");
    const fileName = this.getFileNameFromUrl(this.downloadUrl);

    // Create the object to send to API
    const medialog = {
      email: this.downloadEmail,
      filePath: existingPath,
    };

    // First, call addDownloadMedialog API
    this.mediaService.addDownloadMedialog(medialog).subscribe({
      next: response => {
        console.log("Download log saved:", response);

        // Now proceed to download the file
        this.mediaService.downloadFile(fileName).subscribe({
          next: blob => {
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement("a");
            link.href = url;
            link.download = fileName;
            link.click();
            window.URL.revokeObjectURL(url);

            console.log(`Download successful for ${fileName}`);
            this.isDownloading = false;
            setTimeout(() => this.closeDownloadModal(), 1000);
          },
          error: err => {
            console.error("Download failed", err);
            this.emailError = "Download failed. Please try again.";
            this.downloadSuccess = false;
            this.isDownloading = false;
          },
        });
      },
      error: err => {
        console.error("Error logging download:", err);
        this.emailError = "Could not log your download. Please try again.";
        this.isDownloading = false;
      },
    });
  }

  getFileNameFromUrl(url: string): string {
    return url.substring(url.lastIndexOf("/") + 1);
  }

  closeDownloadModal() {
    const modal = (window as any).bootstrap.Modal.getOrCreateInstance(
      document.getElementById("downloadModal"),
    );
    modal.hide();
    this.downloadSuccess = false;
    this.downloadEmail = "";
  }

  isValidEmail(email: string): boolean {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  goBack() {
    window.history.back(); // Or use Angular's router if preferred
    // this.router.navigate(['/your-previous-page']);
  }
}
