import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

@Injectable({
  providedIn: "root",
})
export class CommonDeleteService {
  constructor(private http: HttpClient) {}

  delete(url: string, idKey: string, id: any): Observable<any> {
    return this.http.delete(`${url}?${idKey}=${id}`);
  }
}
