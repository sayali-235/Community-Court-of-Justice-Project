import { Component } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { MessagecenterService } from "../../../Services/messagecenter/messagecenter.service";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { Messagecenter } from "../../../Model/messagecenter/messagecenter";

@Component({
  selector: "app-seereplies",
  standalone: true,
  imports: [BackButtonComponent, CommonModule, FormsModule],
  templateUrl: "./seereplies.component.html",
  styleUrl: "./seereplies.component.css",
})
export class SeerepliesComponent {
  searchedcontent: any | null = null;
  isLoading: boolean = false;
  isNotFound: boolean = false;
  menuOpen = false;
  messageId?: string | null | undefined;
  messages: Messagecenter[] = [];

  constructor(
    private route: ActivatedRoute,
    private messagecenterservice: MessagecenterService,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.getAllMessages();

    this.route.queryParamMap.subscribe(params => {
      this.messageId = params.get("messageId");

      if (this.messageId) {
        this.fetchMessageById(this.messageId);
      }
    });
  }

  private fetchMessageById(id: string): void {
    this.isLoading = true;
    this.isNotFound = false;
    this.searchedcontent = null;

    this.messagecenterservice.getMessageById(id).subscribe({
      next: data => {
        this.isLoading = false;
        if (data) {
          this.searchedcontent = data;
          console.log(this.searchedcontent);
        } else {
          this.isNotFound = true;
        }
      },
      error: () => {
        this.isLoading = false;
        this.isNotFound = true;
      },
    });
  }

  getAllMessages(): void {
    this.messagecenterservice.getAllMessages().subscribe((messages: any[]) => {
      this.messages = messages;
      console.log(this.messages);
    });
  }
}
