import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Banner } from "../../Model/banner";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class BannerService {
  constructor(private http: HttpClient) {}
  getBanner(): Observable<Banner[]> {
    return this.http.get<Banner[]>(`${APP_CONSTANTS.apiUrls.banner}/Banner`);
  }

  // addBanner()
  addBanner(banner: Banner): Observable<any> {
    return this.http.post(`${APP_CONSTANTS.apiUrls.banner}/AddBanner`, banner);
  }
  updateBanner(banner: Banner): Observable<Banner> {
    return this.http.put<Banner>(
      `${APP_CONSTANTS.apiUrls.banner}/UpdateBanner?bannerId=${banner.bannerId}`,
      banner,
    );
  }
  getBannerById(bannerId: number): Observable<Banner> {
    return this.http.get<Banner>(`${APP_CONSTANTS.apiUrls.banner}/BannerById?bannerId=${bannerId}`);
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
