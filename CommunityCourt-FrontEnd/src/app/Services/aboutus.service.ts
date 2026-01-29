import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { Aboutuscontent } from "../Model/aboutuscontent";
import { APP_CONSTANTS } from "../constants";

@Injectable({
  providedIn: "root",
})
export class AboutusService {
  constructor(private http: HttpClient) {}

  getAboutUsContent(): Observable<Aboutuscontent[]> {
    return this.http.get<Aboutuscontent[]>(`${APP_CONSTANTS.apiUrls.aboutusUrl}`);
  }

  getSections(): Observable<any[]> {
    return this.http.get<any[]>(`${APP_CONSTANTS.apiUrls.aboutusUrl}/aboutUsSection`);
  }

  // https://localhost:7173/api/AboutUs/GetContentByMenuIdAndLanguageId?menuId=13&languageId=1
  getAboutUsContentByMenuId(menuId: number, lan: number): Observable<Aboutuscontent[]> {
    return this.http.get<Aboutuscontent[]>(
      `${APP_CONSTANTS.apiUrls.aboutusUrl}/GetContentByMenuIdAndLanguageId?menuId=${menuId}&languageId=${lan}`,
    );
  }

  getAboutUsContentByMenusId(menuId: number): Observable<Aboutuscontent[]> {
    return this.http.get<Aboutuscontent[]>(
      `${APP_CONSTANTS.apiUrls.aboutusUrl}/ContentByMenuId?menuId=${menuId}`,
    );
  }

  getAboutUsContentBySectionId(sectionId: number): Observable<Aboutuscontent[]> {
    return this.http.get<Aboutuscontent[]>(
      `${APP_CONSTANTS.apiUrls.aboutusUrl}/GetBySectionId?sectionId=${sectionId}`,
    );
  }

  //https://localhost:7173/api/AboutUs/GetBysectionIdAndLanguageId?sectionId=9&languageId=2
  getContentBySectionIdAndLanguageId(sectionId: number, languageId: number): Observable<number> {
    return this.http.get<number>(
      `${APP_CONSTANTS.apiUrls.aboutusUrl}/GetBysectionIdAndLanguageId?sectionId=${sectionId}&languageId=${languageId}`,
    );
  }

  addAboutUsContent(aboutuscontent: Aboutuscontent): Observable<Aboutuscontent> {
    //console.log(aboutuscontent);
    return this.http.post<Aboutuscontent>(`${APP_CONSTANTS.apiUrls.aboutusUrl}`, aboutuscontent);
  }

  updateAbout(about: Aboutuscontent): Observable<Aboutuscontent> {
    return this.http.put<Aboutuscontent>(
      `${APP_CONSTANTS.apiUrls.aboutusUrl}/${about.aboutUsContentId}`,
      about,
    );
  }

  getAboutById(id: number): Observable<Aboutuscontent> {
    return this.http.get<Aboutuscontent>(`${APP_CONSTANTS.apiUrls.aboutusUrl}/${id}`);
  }

  deleteAboutUsContent(contentId: number): Observable<void> {
    return this.http.delete<void>(
      `${APP_CONSTANTS.apiUrls.aboutusUrl}?aboutUsContentId=${contentId}`,
    );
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
