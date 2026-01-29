import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Contactinfo } from "../../Model/footer/contactinfo/contactinfo";
import { Observable } from "rxjs";
import { APP_CONSTANTS } from "../../constants";
import { QuickLink } from "../../Model/footer/quick-link/quick-info";
import { Legal } from "../../Model/footer/legal/legal";

@Injectable({
  providedIn: "root",
})
export class FooterService {
  constructor(private http: HttpClient) {}

  getFooterDataById(type: string, id: string): Observable<any> {
    let apiEndpointFnName = "";
    let idKey = "";

    if (type === "contact-information") {
      apiEndpointFnName = "GetContactInfoById";
      idKey = "contactInfoId";
    } else if (type === "vacancies") {
      apiEndpointFnName = "GetVacancyById";
      idKey = "vacancyId";
    } else if (type === "invitations-to-tenders") {
      apiEndpointFnName = "GetTenderById";
      idKey = "tenderId";
    } else if (type === "quick-links") {
      apiEndpointFnName = "GetQuickLinkById";
      idKey = "quickLinkId";
    } else if (type === "legal") {
      apiEndpointFnName = "GetLegalById";
      idKey = "legalId";
    }

    return this.http.get<any>(
      `${APP_CONSTANTS.apiUrls.footer}/${apiEndpointFnName}?${idKey}=${id}`,
    );
  }

  getFooterContactInfo(lan: number): Observable<Contactinfo[]> {
    return this.http.get<Contactinfo[]>(
      `${APP_CONSTANTS.apiUrls.footer}/GetAllContactInfo?LanguageId=${lan}`,
    );
  }

  getAdminFooterList(type: string): Observable<any> {
    return this.http.get(`${APP_CONSTANTS.apiUrls.footer}/${type}`);
  }

  getAdminFooterContactInfo(): Observable<Contactinfo[]> {
    return this.http.get<Contactinfo[]>(`${APP_CONSTANTS.apiUrls.footer}/GetAllContactInfo`);
  }

  addFooterData(data: any, type: string): Observable<any> {
    let apiEndpointFnName = "";

    if (type === "contact-information") {
      apiEndpointFnName = "AddContactInfo";
    } else if (type === "vacancies") {
      apiEndpointFnName = "AddVacancy";
    } else if (type === "invitations-to-tenders") {
      apiEndpointFnName = "AddTender";
    } else if (type === "quick-links") {
      apiEndpointFnName = "addQuickLink";
    } else if (type === "legal") {
      apiEndpointFnName = "AddLegal";
    }

    return this.http.post<any>(`${APP_CONSTANTS.apiUrls.footer}/${apiEndpointFnName}`, data);
  }

  updateFooterData(data: any, type: string, id: string): Observable<any> {
    let apiEndpointFnName = "";
    let idKey = "";

    if (type === "contact-information") {
      apiEndpointFnName = "UpdateContactInfo";
      idKey = "contactInfoId";
    } else if (type === "vacancies") {
      apiEndpointFnName = "UpdateVacancy";
      idKey = "vacancyId";
    } else if (type === "invitations-to-tenders") {
      apiEndpointFnName = "UpdateTender";
      idKey = "tenderId";
    } else if (type === "quick-links") {
      apiEndpointFnName = "updateQuickLink";
      idKey = "quickLinkId";
    } else if (type === "legal") {
      apiEndpointFnName = "UpdateLegal";
      idKey = "legalId";
    }

    return this.http.put<any>(
      `${APP_CONSTANTS.apiUrls.footer}/${apiEndpointFnName}?${idKey}=${id}`,
      data,
    );
  }

  addFooterContactInfo(contactInfo: Contactinfo): Observable<Contactinfo> {
    return this.http.post<Contactinfo>(
      `${APP_CONSTANTS.apiUrls.footer}/AddContactInfo`,
      contactInfo,
    );
  }

  getFooterQuickLink(language: number): Observable<QuickLink[]> {
    return this.http.get<QuickLink[]>(
      `${APP_CONSTANTS.apiUrls.footer}/getAllQuickLinks?lan=${language}`,
    );
    // return this.http.get<QuickLink[]>(`${APP_CONSTANTS.apiUrls.footer}/getAllQuickLinks`);
  }

  getFooterLegal(language: number): Observable<Legal[]> {
    return this.http.get<Legal[]>(`${APP_CONSTANTS.apiUrls.footer}/GetAllLegal?lan=${language}`);
    // return this.http.get<Legal[]>(`${APP_CONSTANTS.apiUrls.footer}/GetAllLegal`);
  }
}
