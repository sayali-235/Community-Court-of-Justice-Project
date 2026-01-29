import { Component } from "@angular/core";
import { MessagecenterService } from "../../../Services/messagecenter/messagecenter.service";
import { Messagecenter } from "../../../Model/messagecenter/messagecenter";
import { APP_CONSTANTS } from "../../../constants";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";

@Component({
  selector: "app-viewreplies",
  standalone: true,
  imports: [BackButtonComponent, AdminTableComponent, AdminTableComponent],
  templateUrl: "./viewreplies.component.html",
  styleUrl: "./viewreplies.component.css",
})
export class ViewrepliesComponent {
  constructor(private messagecenterservice: MessagecenterService) {}
  messages: Messagecenter[] = [];

  mannageMessageViewLink = `/admin/see-replies`;
  searchurl = `${APP_CONSTANTS.apiUrls.messageCenter}/getReplies`;

  headers = [
    { key: "name", label: "Name" },
    { key: "email", label: "E-Mail" },
  ];

  ngOnInit() {
    this.getAllMessages();
  }

  getAllMessages(): void {
    this.messagecenterservice.getReplies().subscribe((messages: any[]) => {
      this.messages = messages;
      console.log(this.messages);
    });
  }
}
