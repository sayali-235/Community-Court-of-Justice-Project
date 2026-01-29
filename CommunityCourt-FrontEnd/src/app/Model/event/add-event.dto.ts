export interface AddEventDto {
  title: string;
  case_Id: number;
  languageId: number;
  event_Type: string;
  eventDate: string; // ISO format
  file?: File;
  fileUrl?: string;
}
