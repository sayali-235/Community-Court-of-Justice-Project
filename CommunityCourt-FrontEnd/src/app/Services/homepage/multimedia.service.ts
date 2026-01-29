import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { map, Observable } from "rxjs";
import { Multimedia } from "../../Model/multimedia";
import { APP_CONSTANTS } from "../../constants";
import { Downloadmedialog } from "../../Model/downloadMedialog/downloadmedialog";

@Injectable({
  providedIn: "root",
})
export class MultimediaService {
  constructor(private http: HttpClient) {}

  getMultimedia(): Observable<Multimedia[]> {
    return this.http.get<Multimedia[]>(`${APP_CONSTANTS.apiUrls.multimedia}`);
  }
  getMultimediaUnique(): Observable<Multimedia[]> {
    return this.http.get<Multimedia[]>(`${APP_CONSTANTS.apiUrls.multimedia}/GetMultimediaUnique`);
  }
  addMultimedia(multimedia: FormData): Observable<any> {
    return this.http.post(`${APP_CONSTANTS.apiUrls.multimedia}/AddMultimedia`, multimedia);
  }

  addDownloadMedialog(medialog: Downloadmedialog): Observable<Downloadmedialog> {
    return this.http.post(`${APP_CONSTANTS.apiUrls.downloadMedialogs}`, medialog);
  }

  updateMultimedia(formData: FormData): Observable<any> {
    const multimediaId = formData.get("id");
    return this.http.put(
      `${APP_CONSTANTS.apiUrls.multimedia}/UpdateMultimedia?id=${multimediaId}`,
      formData,
    );
  }

  getMultimediaById(id: number): Observable<Multimedia> {
    return this.http.get<Multimedia>(
      `${APP_CONSTANTS.apiUrls.multimedia}/MultimediaById?multimediaId=${id}`,
    );
  }

  uploadFile(formData: FormData): Observable<any> {
    return this.http.post<{ fileName: string }>(
      `${APP_CONSTANTS.apiUrls.file}/FileUpload`,
      formData,
    );
  }

  updateImage(newFile: File, oldFileName: string): Observable<any> {
    const formData = new FormData();
    formData.append("file", newFile);
    formData.append("oldFileName", oldFileName);

    return this.http.put(
      `${APP_CONSTANTS.apiUrls.file}/UpdateFile?oldFileName=${encodeURIComponent(oldFileName)}`,
      formData,
    );
  }

  deleteFile(fileName: string): Observable<any> {
    console.log("filename", fileName);

    return this.http.delete(`${APP_CONSTANTS.apiUrls.file}/DeleteFile`, {
      params: { fileName },
    });
  }

  downloadFile(fileName: string): Observable<Blob> {
    return this.http.get(`${APP_CONSTANTS.apiUrls.file}/FileDownload?fileName=${fileName}`, {
      responseType: "blob",
    });
  }
}
