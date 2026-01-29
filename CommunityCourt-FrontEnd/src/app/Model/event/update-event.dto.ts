export interface UpdateEventDto {
  title: string;
  case_Id: number;
  languageId: number;
  event_Type: string;
  eventDate: string;
  file?: File;
  fileUrl?: string;
}
