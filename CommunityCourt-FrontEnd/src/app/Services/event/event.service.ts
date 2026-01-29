import { HttpClient, HttpParams } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { AddEventDto } from "../../Model/event/add-event.dto";
import { UpdateEventDto } from "../../Model/event/update-event.dto";
import { APP_CONSTANTS } from "../../constants"; // Adjust path as needed
import { Events } from "../../Model/event/events.model";

@Injectable({
  providedIn: "root",
})
export class EventService {
  private baseUrl = `${APP_CONSTANTS.apiBaseUrl}/api/Event`;

  constructor(private http: HttpClient) {}

  // Return private URL for an event file/image
  getPrivateFileUrl(filePath?: string | null): string {
    return filePath ? `${APP_CONSTANTS.apiBaseUrl}/${filePath}` : "";
  }

  // Get all events by type
  getAllEventsByType(eventType: string): Observable<Events[]> {
    const params = new HttpParams().set("EventType", eventType);
    return this.http.get<Events[]>(`${this.baseUrl}/GetAllEventByEventType`, { params });
  }
  getallEvents(): Observable<Events[]> {
    return this.http.get<Events[]>(`${this.baseUrl}/GetAllEventByEventType`);
  }
  // getLegalResource(): Observable<Legalresource[]> {
  //   return this.http.get<Legalresource[]>(
  //     `${APP_CONSTANTS.apiUrls.legalresource}/GetAllLegalResource`,
  //   );
  // }

  //get archieved proceedings
  getAllArchievedProceedings(): Observable<Events[]> {
    return this.http.get<Events[]>(`${this.baseUrl}/GetAllArchievedProceedings`);
  }

  // Get specific event by ID
  getEventById(eventId: number): Observable<Events> {
    return this.http.get<Events>(`${this.baseUrl}/GetEventByEventId?eventId=${eventId}`);
  }

  // Add event
  addEvent(formData: FormData): Observable<AddEventDto> {
    return this.http.post<AddEventDto>(`${this.baseUrl}/AddEvent`, formData);
  }

  // Update event
  updateEvent(eventId: number, formData: FormData): Observable<UpdateEventDto> {
    return this.http.put<UpdateEventDto>(
      `${this.baseUrl}/UpdateEvent?eventId=${eventId}`,
      formData,
    );
  }

  // Delete event
  deleteEvent(eventId: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/DeleteEvent?eventId=${eventId}`);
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
