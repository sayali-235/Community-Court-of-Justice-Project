import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Faq } from "../../Model/faq/faq";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class FaqService {
  constructor(private http: HttpClient) {}
  getAllFAQs(): Observable<Faq[]> {
    return this.http.get<Faq[]>(`${APP_CONSTANTS.apiUrls.faqUrl}/FAQ`);
  }

  addFAQ(faq: Faq): Observable<Faq> {
    return this.http.post<Faq>(`${APP_CONSTANTS.apiUrls.faqUrl}/AddFAQ`, faq);
  }

  // https://localhost:7173/api/Header/UpdateFAQ?faqId=1
  updateFAQ(faq: Faq): Observable<Faq> {
    return this.http.put<Faq>(`${APP_CONSTANTS.apiUrls.faqUrl}/UpdateFAQ?faqId=${faq.fAQId}`, faq);
  }

  // https://localhost:7173/api/Header/FAQById?faqId=1
  getFAQById(faqId: number): Observable<Faq> {
    return this.http.get<Faq>(`${APP_CONSTANTS.apiUrls.faqUrl}/FAQById?faqId=${faqId}`);
  }
}
