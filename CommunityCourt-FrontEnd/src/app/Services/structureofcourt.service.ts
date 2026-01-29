import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Structurecontent } from "../Model/structureofcourt/structurecontent";
import { Observable } from "rxjs/internal/Observable";
import { APP_CONSTANTS } from "../constants";

@Injectable({
  providedIn: "root",
})
export class StructureofcourtService {
  constructor(private http: HttpClient) {}

  getStructureContent(isBackendApiCall: string = ""): Observable<Structurecontent[]> {
    if (isBackendApiCall === "") {
      return this.http.get<Structurecontent[]>(
        `${APP_CONSTANTS.apiUrls.structureofcourt}/GetAllStructureContent`,
      );
    } else {
      return this.http.get<Structurecontent[]>(
        `${APP_CONSTANTS.apiUrls.structureofcourt}/GetAllStructureContent?isBackendApiCall=${isBackendApiCall}`,
      );
    }
  }
  addStructureContent(structurecontent: Structurecontent): Observable<any> {
    return this.http.post(
      `${APP_CONSTANTS.apiUrls.structureofcourt}/AddStructureContent`,
      structurecontent,
    );
  }
  uploadImage(fileData: FormData) {
    return this.http.post<{ message: string; fileName: string }>(
      `${APP_CONSTANTS.apiUrls.file}/FileUpload`,
      fileData,
    );
  }
  updateStructureContent(structureContent: Structurecontent): Observable<Structurecontent> {
    return this.http.put<Structurecontent>(
      `${APP_CONSTANTS.apiUrls.structureofcourt}/UpdateStructureContent?id=${structureContent.id}`,
      structureContent,
    );
  }
  getStructureContentById(id: number): Observable<Structurecontent> {
    return this.http.get<Structurecontent>(
      `${APP_CONSTANTS.apiUrls.structureofcourt}/GetStructureContentById?id=${id}`,
    );
  }
  getContentByStructureContentParentId(
    structureContentParentId: number,
  ): Observable<Structurecontent[]> {
    return this.http.get<Structurecontent[]>(
      `${APP_CONSTANTS.apiUrls.structureofcourt}/GetContentByStructureContentParentId?structureContentParentId=${structureContentParentId}`,
    );
  }
  updateImage(newFile: File, oldFileName: string): Observable<any> {
    const formData = new FormData();
    formData.append("file", newFile);

    return this.http.put(
      `${APP_CONSTANTS.apiUrls.file}/UpdateFile?oldFileName=${encodeURIComponent(oldFileName)}`,
      formData,
    );
  }
}
