import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

@Injectable({
  providedIn: "root",
})
export class CommonSearchService {
  constructor(private http: HttpClient) {}

  // search(url: string, activeFilters: any): Observable<any> {
  //   let params = "";

  //   let array = Object.entries(activeFilters);
  //   for (let index = 0; index < array.length; index++) {
  //     const element: any = array[index];
  //     if (params === "") {
  //       params = `${element[0]}=${element[1]}`;
  //     } else {
  //       params += `&${element[0]}=${element[1]}`;
  //     }
  //   }

  //   return this.http.get(`${url}?${params}`);
  // }

  search(url: string, activeFilters?: any, isSearchParam: string = ""): Observable<any> {
    // If activeFilters are provided, construct params
    if (activeFilters && Object.keys(activeFilters).length > 0) {
      let params = "";

      if (isSearchParam !== "") {
        params = isSearchParam;
      }

      let array = Object.entries(activeFilters);
      for (let index = 0; index < array.length; index++) {
        const element: any = array[index];
        if (params === "") {
          params = `${element[0]}=${element[1]}`;
        } else {
          params += `&${element[0]}=${element[1]}`;
        }
      }

      // If URL already has '?', append with '&'
      const finalUrl = url.includes("?") ? `${url}&${params}` : `${url}?${params}`;
      return this.http.get(finalUrl);
    }

    if (isSearchParam !== "") {
      url += `?${isSearchParam}`;
    }

    // If no active filters, use URL directly
    return this.http.get(url);
  }
}
