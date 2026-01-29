import { Component } from "@angular/core";
import { MultimediaService } from "../../Services/multimedia.service";
import { DomSanitizer, SafeHtml } from "@angular/platform-browser";
@Component({
  selector: "app-multimedia",
  standalone: true,
  imports: [],
  templateUrl: "./multimedia.component.html",
  styleUrl: "./multimedia.component.css",
})
export class MultimediaComponent {
  mediaHtml: SafeHtml = "";

  constructor(
    private multimediaService: MultimediaService,
    private sanitizer: DomSanitizer,
  ) {}

  showMedia(type: "audio" | "video" | "image", url: string) {
    const rawHtml = this.multimediaService.getMediaTag(type, url);
    this.mediaHtml = this.sanitizer.bypassSecurityTrustHtml(rawHtml);
  }
}
