import { HttpClient, HttpParams } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../constants";
import { Publication } from "../Model/publication/publication";
import { Multimedia } from "../Model/multimedia";

@Injectable({
  providedIn: "root",
})
export class MultimediaService {
  constructor(private http: HttpClient) {}

  getMediaTag(mediaType: "audio" | "video" | "image", sourceUrl: string): string {
    switch (mediaType) {
      case "audio":
        return `<audio controls><source src="${sourceUrl}" type="audio/mpeg">Your browser does not support audio.</audio>`;
      case "video":
        return `<video width="400" controls><source src="${sourceUrl}" type="video/mp4">Your browser does not support video.</video>`;
      case "image":
        return `<img src="${sourceUrl}" alt="Image" width="300" />`;
      default:
        return "Unsupported media type.";
    }
  }

  getPublicationByType(type: string): Observable<any[]> {
    return this.http.get<any[]>(`${APP_CONSTANTS.apiUrls.multimedia}/getAllByType?type=${type}`);
  }

  addPublication(publication: Publication): Observable<Publication> {
    return this.http.post<Publication>(
      `${APP_CONSTANTS.apiUrls.multimedia}/addPublication`,
      publication,
    );
  }

  updatePublication(publication: Publication): Observable<Publication> {
    return this.http.put<Publication>(
      `${APP_CONSTANTS.apiUrls.multimedia}/updatePublication?id=${publication.id}`,
      publication,
    );
  }

  getPublicationById(id: number): Observable<Publication> {
    return this.http.get<Publication>(
      `${APP_CONSTANTS.apiUrls.multimedia}/getPublicationById?id=${id}`,
    );
  }

  getTypes(): Observable<any[]> {
    return this.http.get<any[]>(`${APP_CONSTANTS.apiUrls.multimedia}/getTypes`);
  }

  getMultimedia(): Observable<Multimedia[]> {
    return this.http.get<Multimedia[]>(`${APP_CONSTANTS.apiUrls.multimedia}`);
  }

  // getAllPublication(searchText?: string, type?: string): Observable<Publication[]> {
  //   let params = new HttpParams();

  //   if (searchText) {
  //     params = params.set("searchText", searchText);
  //   }

  //   return this.http.get<Publication[]>(`${APP_CONSTANTS.apiUrls.multimedia}/getAllPublication`, {
  //     params,
  //   });
  // }

  getAllPublication(searchText?: string, type?: string): Observable<Publication[]> {
    let params = new HttpParams();

    if (searchText) {
      params = params.set("searchText", searchText);
    }

    if (type) {
      params = params.set("type", type);
    }

    return this.http.get<Publication[]>(`${APP_CONSTANTS.apiUrls.multimedia}/getAllPublication`, {
      params,
    });
  }
}
