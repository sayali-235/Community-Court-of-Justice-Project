import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../constants";

@Injectable({
  providedIn: "root",
})
export class LanguageService {
  // private apiUrl = "https://localhost:7173/api/Language";
  constructor(private http: HttpClient) {}

  getLanguages(): Observable<any[]> {
    return this.http.get<any[]>(`${APP_CONSTANTS.apiUrls.language}`);
  }
}
