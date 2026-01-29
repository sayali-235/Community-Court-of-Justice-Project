import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Legalresource } from "../../Model/Legalresource/legalresource";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class LegalResourceService {
  constructor(private http: HttpClient) {}

  getLegalResource(): Observable<Legalresource[]> {
    return this.http.get<Legalresource[]>(
      `${APP_CONSTANTS.apiUrls.legalresource}/GetAllLegalResource`,
    );
  }
  //addlegalresource
  addLegalResource(legalresource: Legalresource): Observable<any> {
    return this.http.post(`${APP_CONSTANTS.apiUrls.legalresource}/AddLegalResource`, legalresource);
  }
  //updateLegalresource
  updateLegalResource(legalresource: Legalresource): Observable<Legalresource> {
    return this.http.put<Legalresource>(
      `${APP_CONSTANTS.apiUrls.legalresource}/UpdateLegalResource?legalResourceId=${legalresource.legalResourceId}`,
      legalresource,
    );
  }
  getLegalResourceById(legalResourceId: number): Observable<Legalresource> {
    return this.http.get<Legalresource>(
      `${APP_CONSTANTS.apiUrls.legalresource}/GetLegalResourceById?legalResourceId=${legalResourceId}`,
    );
  }
  getLegalResourceByMenuId(menuId: number): Observable<Legalresource> {
    return this.http.get<Legalresource>(
      `${APP_CONSTANTS.apiUrls.legalresource}/GetContentByMenuId?menuId=${menuId}`,
    );
  }
  getLegalResourceContentByPageType(pageType: string): Observable<Legalresource[]> {
    return this.http.get<Legalresource[]>(
      `${APP_CONSTANTS.apiUrls.legalresource}/GetContentByPageType?pageType=${pageType}`,
    );
  }
  uploadFile(formData: FormData): Observable<any> {
    return this.http.post<{ fileName: string }>(
      `${APP_CONSTANTS.apiUrls.file}/FileUpload`,
      formData,
    );
  }
  downloadFile(fileName: string): Observable<Blob> {
    return this.http.get(`${APP_CONSTANTS.apiUrls.file}/FileDownload?fileName=${fileName}`, {
      responseType: "blob", // <-- VERY IMPORTANT
    });
  }

  uploadImage(fileData: FormData) {
    return this.http.post<{ message: string; fileName: string }>(
      `${APP_CONSTANTS.apiUrls.file}/FileUpload`,
      fileData,
    );
  }
  updateImage(newFile: File, oldFileName: string): Observable<any> {
    const formData = new FormData();
    formData.append("file", newFile);

    return this.http.put(
      `${APP_CONSTANTS.apiUrls.file}/UpdateFile?oldFileName=${encodeURIComponent(oldFileName)}`,
      formData,
    );
  }
}
