import { Injectable } from "@angular/core";
import { APP_CONSTANTS } from "../../constants";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";
import { map } from "rxjs/operators";

@Injectable({
  providedIn: "root",
})
export class CaseService {
  public apiUrl = `${APP_CONSTANTS.apiUrls.cases}`;
  constructor(private http: HttpClient) {}

  getAllCases(filters?: any): Observable<any[]> {
    const params = filters ? new HttpParams({ fromObject: filters }) : undefined;
    return this.http.get<any[]>(`${this.apiUrl}/getAllCases`, { params });
  }

  getCaseById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  createCase(payload: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, payload);
  }

  updateCase(id: number, formData: FormData): Observable<any> {
    return this.http.put(`${this.apiUrl}/cases/${id}`, formData);
  }

  deleteCase(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
  downloadFile(fileName: string): Observable<Blob> {
    return this.http.get(`${APP_CONSTANTS.apiUrls.file}/FileDownload?fileName=${fileName}`, {
      responseType: "blob", // <-- VERY IMPORTANT
    });
  }

  getCaseDocumentPathById(id: number): Observable<string | null> {
    return this.http
      .get<any>(`${this.apiUrl}/${id}`)
      .pipe(map(response => response.documentPath || null));
  }
}
