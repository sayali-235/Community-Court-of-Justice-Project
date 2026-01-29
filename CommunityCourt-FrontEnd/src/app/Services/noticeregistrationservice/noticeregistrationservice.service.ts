import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Noticeregistration } from "../../Model/noticeregistration/noticeregistration";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class NoticeregistrationserviceService {
  constructor(private http: HttpClient) {}

  getAllNoticeRegistration(): Observable<Noticeregistration[]> {
    return this.http.get<Noticeregistration[]>(`${APP_CONSTANTS.apiUrls.noticeRegistration}`);
  }

  addNotice(noticeRegistration: Noticeregistration): Observable<Noticeregistration> {
    //console.log(aboutuscontent);
    return this.http.post<Noticeregistration>(
      `${APP_CONSTANTS.apiUrls.noticeRegistration}`,
      noticeRegistration,
    );
  }

  // https://localhost:7173/api/NoticeOfRegistration?noticeRegistrationId=15
  updateNotice(noticeRegistration: Noticeregistration): Observable<Noticeregistration> {
    return this.http.put<Noticeregistration>(
      `${APP_CONSTANTS.apiUrls.noticeRegistration}?noticeRegistrationId=${noticeRegistration.id}`,
      noticeRegistration,
    );
  }

  getNoticeById(id: number): Observable<Noticeregistration> {
    return this.http.get<Noticeregistration>(
      `${APP_CONSTANTS.apiUrls.noticeRegistration}/GetByNoticeRegistrationId?noticeRegistrationId=${id}`,
    );
  }
}
