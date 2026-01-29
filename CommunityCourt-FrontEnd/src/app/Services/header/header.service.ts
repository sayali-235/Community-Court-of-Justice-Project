import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class HeaderService {
  constructor(private http: HttpClient) {}

  getHeader(): Observable<any> {
    return this.http.get(`${APP_CONSTANTS.apiUrls.getHeaderUrl}`);
  }

  getHeaderById(id: string): Observable<any> {
    console.log({ editId: id });
    return this.http.get(`${APP_CONSTANTS.apiUrls.getHeaderUrl}/${id}`);
  }

  addHeader(headerData: any): Observable<any> {
    return this.http.post(`${APP_CONSTANTS.apiUrls.getHeaderUrl}`, headerData);
  }
  updateHeader(id: string, headerData: any): Observable<any> {
    console.log({ headerData });
    return this.http.put(`${APP_CONSTANTS.apiUrls.getHeaderUrl}/${id}`, headerData);
    // headerData["id"] = id;
    // return this.http.put(`${APP_CONSTANTS.apiUrls.getHeaderUrl}`, headerData);
  }
}
