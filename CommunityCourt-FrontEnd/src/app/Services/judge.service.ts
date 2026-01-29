import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Judge } from "../Model/structureofcourt/judge";
import { APP_CONSTANTS } from "../constants";
import { Observable } from "rxjs";

@Injectable({
  providedIn: "root",
})
export class JudgeService {
  constructor(private http: HttpClient) {}

  getJudgeByJugeType(judgeType: string): Observable<Judge[]> {
    return this.http.get<Judge[]>(
      `${APP_CONSTANTS.apiUrls.judge}/GetAllJudgeByJudgeType?judgeType=${judgeType}`,
    );
  }
  //AddJudge
  addJudge(judge: Judge): Observable<any> {
    return this.http.post<Judge[]>(`${APP_CONSTANTS.apiUrls.judge}/AddJudge`, judge);
  }

  updateJudge(judge: Judge): Observable<Judge> {
    return this.http.put<Judge>(`${APP_CONSTANTS.apiUrls.judge}/UpdateJudge?id=${judge.id}`, judge);
  }
  getJudgeById(id: number): Observable<Judge> {
    return this.http.get<Judge>(`${APP_CONSTANTS.apiUrls.judge}/GetJudgeById?id=${id}`);
  }
  uploadImage(fileData: FormData) {
    return this.http.post<{ message: string; fileName: string }>(
      `${APP_CONSTANTS.apiUrls.file}/FileUpload`,
      fileData,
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
