import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { APP_CONSTANTS } from "../constants";

@Injectable({
  providedIn: "root",
})
export class FileService {
  constructor(private http: HttpClient) {}

  uploadFile(file: File) {
    const formData = new FormData();
    formData.append("file", file);
    return this.http.post(`${APP_CONSTANTS.apiUrls.file}/FileUpload`, formData);
  }

  downloadFile(fileName: string) {
    return this.http.get(`${APP_CONSTANTS.apiUrls.file}/FileDownload?fileName=${fileName}`, {
      responseType: "blob",
    });
  }
}
