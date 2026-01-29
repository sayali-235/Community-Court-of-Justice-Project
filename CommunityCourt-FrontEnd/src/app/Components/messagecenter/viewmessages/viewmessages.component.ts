import { Component } from "@angular/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { Messagecenter } from "../../../Model/messagecenter/messagecenter";
import { MessagecenterService } from "../../../Services/messagecenter/messagecenter.service";
import { APP_CONSTANTS } from "../../../constants";

@Component({
  selector: "app-viewmessages",
  standalone: true,
  imports: [BackButtonComponent, AdminTableComponent],
  templateUrl: "./viewmessages.component.html",
  styleUrl: "./viewmessages.component.css",
})
export class ViewmessagesComponent {
  constructor(private messagecenterservice: MessagecenterService) {}
  messages: Messagecenter[] = [];

  deleteurl = `${APP_CONSTANTS.apiUrls.messageCenter}`;
  searchurl = `${APP_CONSTANTS.apiUrls.messageCenter}`;

  mannageMessageViewLink = `/admin/reply-message`;
  headers = [
    { key: "name", label: "Name" },
    { key: "email", label: "E-Mail" },
    { key: "status", label: "Status", disableSort: true },
  ];

  ngOnInit() {
    this.getAllMessages();
  }

  getAllMessages(): void {
    this.messagecenterservice.getMessagesandQuestions().subscribe((messages: any[]) => {
      this.messages = messages.map(message => ({
        ...message,
        status: message.isActive ? "Request" : "Replied",
      }));
    });
    console.log({ messages: this.messages });
  }
}
