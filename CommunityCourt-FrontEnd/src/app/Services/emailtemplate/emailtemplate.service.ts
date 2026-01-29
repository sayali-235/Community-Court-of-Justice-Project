import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Emailtemplate } from "../../Model/emailtemplate/emailtemplate";
import { APP_CONSTANTS } from "../../constants";
import { Observable } from "rxjs";

@Injectable({
  providedIn: "root",
})
export class EmailtemplateService {
  constructor(private http: HttpClient) {}

  getAllTemplates(): Observable<Emailtemplate[]> {
    return this.http.get<Emailtemplate[]>(`${APP_CONSTANTS.apiUrls.emailtemplate}/getAllTemplates`);
  }

  updateTemp(temp: Emailtemplate): Observable<Emailtemplate> {
    return this.http.put<Emailtemplate>(
      `${APP_CONSTANTS.apiUrls.emailtemplate}?id=${temp.id}`,
      temp,
    );
  }

  getTempById(id: number): Observable<Emailtemplate> {
    return this.http.get<Emailtemplate>(
      `${APP_CONSTANTS.apiUrls.emailtemplate}/GetTemplateById?id=${id}`,
    );
  }
}
