import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/internal/Observable";
import { Causeorganogram } from "../Model/structureofcourt/causeorganogram";
import { APP_CONSTANTS } from "../constants";

@Injectable({
  providedIn: "root",
})
export class CauseorganogramService {
  constructor(private http: HttpClient) {}

  getCauseOrganogram(typeofPage: string): Observable<Causeorganogram[]> {
    return this.http.get<Causeorganogram[]>(
      `${APP_CONSTANTS.apiUrls.organogram}/GetContentByTypeofPage?typeofPage=${typeofPage}`,
    );
  }

  addCauseOrganogram(causeOrganogram: Causeorganogram, typeofPage: string): Observable<any> {
    return this.http.post<Causeorganogram[]>(
      `${APP_CONSTANTS.apiUrls.organogram}/AddCauseOrganogram?typeofPage=${typeofPage}`,
      causeOrganogram,
    );
  }
  updateOrganogram(causeorganogram: Causeorganogram): Observable<Causeorganogram> {
    return this.http.put<Causeorganogram>(
      `${APP_CONSTANTS.apiUrls.organogram}/UpdateCauseOrganogram?id=${causeorganogram.id}`,
      causeorganogram,
    );
  }
  getOrganogramById(id: number): Observable<Causeorganogram> {
    return this.http.get<Causeorganogram>(
      `${APP_CONSTANTS.apiUrls.organogram}/GetCauseOrganogramById?id=${id}`,
    );
  }
  uploadFile(formData: FormData): Observable<any> {
    return this.http.post<{ fileName: string }>(
      `${APP_CONSTANTS.apiUrls.file}/FileUpload`,
      formData,
    );
  }
  updateFile(newFile: File, oldFileName: string): Observable<any> {
    const formData = new FormData();
    formData.append("file", newFile);

    return this.http.put(
      `${APP_CONSTANTS.apiUrls.file}/UpdateFile?oldFileName=${encodeURIComponent(oldFileName)}`,
      formData,
    );
  }
}
