import { Injectable } from "@angular/core";
import { Welcomecontent } from "../../Model/welcomecontent";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../../constants";
import { HttpClient } from "@angular/common/http";

@Injectable({
  providedIn: "root",
})
export class WelcomecontentService {
  constructor(private http: HttpClient) {}
  getWelcomeContent(): Observable<Welcomecontent[]> {
    return this.http.get<Welcomecontent[]>(`${APP_CONSTANTS.apiUrls.welcomecontent}`);
  }
}
