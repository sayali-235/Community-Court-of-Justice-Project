export interface Events {
  id: number;
  title: string;
  case_Id: number;
  languageId: number;
  event_Type: string;
  eventDate: string | null;
  fileUrl?: string | null;
  caseTitle?: string;
  // Navigation properties (optional and usually only populated if needed)
  case?: any;
}
