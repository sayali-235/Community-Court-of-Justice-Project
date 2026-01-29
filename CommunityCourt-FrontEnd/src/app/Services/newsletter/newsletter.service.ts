import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { catchError, Observable } from "rxjs";
import { Newsletter } from "../../Model/newsletter/newsletter";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class NewsletterService {
  constructor(private http: HttpClient) {}

  addSubscription(newsletter: Newsletter): Observable<Newsletter> {
    return this.http
      .post<Newsletter>(`${APP_CONSTANTS.apiUrls.newsLetterSubscription}`, newsletter)
      .pipe(
        catchError(error => {
          if (error.status === 409) {
            throw new Error("You are already subscribed.");
          }
          throw new Error("Something went wrong. Please try again.");
        }),
      );
  }

  getAllSubscriptions(): Observable<Newsletter[]> {
    return this.http.get<Newsletter[]>(
      `${APP_CONSTANTS.apiUrls.newsLetterSubscription}/getAllSubscriptions`,
    );
  }
}
