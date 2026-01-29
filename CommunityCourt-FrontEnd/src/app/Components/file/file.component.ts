import { Component } from "@angular/core";
import { FileService } from "../../Services/file.service";
import { CommonModule } from "@angular/common";
import { CommanAlert } from "../../commonFunctions";
@Component({
  selector: "app-file",
  standalone: true,
  imports: [CommonModule],
  templateUrl: "./file.component.html",
  styleUrls: ["./file.component.css"],
})
export class FileComponent {
  selectedFile!: File;
  uploadedFileName: string = "";
  downloadFileName: string = "";

  constructor(private fileService: FileService) {}

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

  upload() {
    if (!this.selectedFile) return;

    this.fileService.uploadFile(this.selectedFile).subscribe({
      next: (res: any) => {
        this.uploadedFileName = res.fileName;
        CommanAlert("Upload successful", "success");
      },
      error: err => {
        CommanAlert("Upload failed: " + (err.error?.error || "Something went wrong"), "error");
      },
    });
  }

  download() {
    if (!this.downloadFileName) return;

    this.fileService.downloadFile(this.downloadFileName).subscribe(blob => {
      const a = document.createElement("a");
      const objectUrl = URL.createObjectURL(blob);
      a.href = objectUrl;
      a.download = this.downloadFileName;
      a.click();
      URL.revokeObjectURL(objectUrl);
    });
  }
}
