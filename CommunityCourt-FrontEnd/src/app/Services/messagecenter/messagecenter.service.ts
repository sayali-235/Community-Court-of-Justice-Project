import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Messagecenter } from "../../Model/messagecenter/messagecenter";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class MessagecenterService {
  constructor(private http: HttpClient) {}

  addMessageCenter(messagecenter: Messagecenter): Observable<Messagecenter> {
    return this.http.post<Messagecenter>(`${APP_CONSTANTS.apiUrls.messageCenter}`, messagecenter);
  }

  getAllMessages(): Observable<Messagecenter[]> {
    return this.http.get<Messagecenter[]>(`${APP_CONSTANTS.apiUrls.messageCenter}/getAllMessages`);
  }

  getReplies(): Observable<Messagecenter[]> {
    return this.http.get<Messagecenter[]>(`${APP_CONSTANTS.apiUrls.messageCenter}/getReplies`);
  }

  getMessagesandQuestions(): Observable<Messagecenter[]> {
    return this.http.get<Messagecenter[]>(`${APP_CONSTANTS.apiUrls.messageCenter}`);
  }

  getMessageById(id: string): Observable<Messagecenter> {
    return this.http.get<Messagecenter>(
      `${APP_CONSTANTS.apiUrls.messageCenter}/getById?messageId=${id}`,
    );
  }

  addReply(messageId: string, messagecenter: Messagecenter): Observable<Messagecenter> {
    return this.http.post<Messagecenter>(
      `${APP_CONSTANTS.apiUrls.messageCenter}/adminreply?messageId=${messageId}`,
      messagecenter,
    );
  }
}
