import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../../constants"; // Adjust path as needed

@Injectable({
  providedIn: "root",
})
export class NewsService {
  private apiUrl = `${APP_CONSTANTS.apiUrls.newsAndUpdates}`;
  constructor(private http: HttpClient) {}

  getCaseImagePreview(filePath: string) {
    // If imagePath is a full URL, just return it directly without HTTP request
    // Otherwise, construct the full URL and return it as an Observable<string>

    const fullUrl = `${APP_CONSTANTS.apiBaseUrl}${filePath}`;

    // You can return an Observable of the URL string directly
    return fullUrl;
  }

  // 1. Get all news
  // getAllNews(): Observable<any[]> {
  //   return this.http.get<any[]>(this.apiUrl);
  // }

  // 1. Get all news with optional filters
  getAllNews(filters?: any): Observable<any[]> {
    const params = filters ? { params: filters } : {};
    return this.http.get<any[]>(`${this.apiUrl}/getAllNewsAndUpdates`, params);
  }

  // 2. Get news by ID
  getNewsById(id: any): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  // 3. Get news by type
  getNewsByType(type: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/type/${type}`);
  }

  // 4. Get current maintenance alerts
  getCurrentMaintenance(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/maintenancealert/current`);
  }

  // 5. Get maintenance history
  getHistoryMaintenance(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/maintenancealert/history`);
  }

  // 6. Create news
  createNews(payload: FormData): Observable<any> {
    return this.http.post<any>(this.apiUrl, payload);
  }

  // 7. Update news by ID
  // updateNews(id: string, newsData: any): Observable<any> {
  //   return this.http.put<any>(`${this.apiUrl}/${id}`, newsData);
  // }

  updateNews(id: number, formData: FormData): Observable<any> {
    // NOTE: use this.apiUrl, not this.baseUrl
    return this.http.put<any>(`${this.apiUrl}/${id}`, formData);
  }

  // 8. Delete news by ID
  deleteNews(id: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
