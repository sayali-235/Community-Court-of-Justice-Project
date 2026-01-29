import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Newsletterlogging } from "../../Model/newsletterlogging/newsletterlogging";
import { HttpClient } from "@angular/common/http";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class NewsletterloggingService {
  constructor(private http: HttpClient) {}

  getAllLogs(): Observable<Newsletterlogging[]> {
    return this.http.get<Newsletterlogging[]>(`${APP_CONSTANTS.apiUrls.newsletterlogs}/getAllLogs`);
  }

  getLogById(id: string): Observable<Newsletterlogging> {
    return this.http.get<Newsletterlogging>(
      `${APP_CONSTANTS.apiUrls.newsletterlogs}/getLogById?Id=${id}`,
    );
  }
}
