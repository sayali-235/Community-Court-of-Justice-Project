import { Injectable } from "@angular/core";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";
import { environment } from "../../../environments/environment";
import { APP_CONSTANTS } from "../../constants";
@Injectable({
  providedIn: "root",
})
export class BrowseCaseService {
  private apiUrl = `${APP_CONSTANTS.apiUrls.browseCases}`;

  constructor(private http: HttpClient) {}

  // getBrowseCases(): Observable<any[]> {
  //   return this.http.get<any[]>(this.apiUrl);
  // }
  getBrowseCases(filters?: any): Observable<any[]> {
    const params = filters ? new HttpParams({ fromObject: filters }) : undefined;
    return this.http.get<any[]>(`${this.apiUrl}/getAllBrowseCases`, { params });
  }
  filterBrowseCases(payload: any): Observable<any> {
    return this.http.post<any[]>(`${this.apiUrl}/filter`, payload);
  }
  getBrowseCaseById(id: string | number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  // Create a new case
  createBrowseCase(data: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, data);
  }

  // Update existing case
  updateBrowseCase(data: any): Observable<any> {
    return this.http.put<any>(this.apiUrl, data); // apiUrl = 'https://localhost:7173/api/BrowseCase'
  }

  // Delete case by ID
  deleteBrowseCase(id: string | number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
