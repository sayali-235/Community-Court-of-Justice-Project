import { Component } from "@angular/core";
import Swal from "sweetalert2";
import { Messagecenter } from "../../../Model/messagecenter/messagecenter";
import { ActivatedRoute, Router } from "@angular/router";
import { MessagecenterService } from "../../../Services/messagecenter/messagecenter.service";
import { FormsModule, NgForm } from "@angular/forms";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";

@Component({
  selector: "app-sendreply",
  standalone: true,
  imports: [FormsModule, BackButtonComponent, CommonModule],
  templateUrl: "./sendreply.component.html",
  styleUrl: "./sendreply.component.css",
})
export class SendreplyComponent {
  adminUserName = "System";
  adminEmail = "ccjneosoft@gmail.com";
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

  showMessagePopup() {
    this.menuOpen = false; // Close the menu if open

    Swal.fire({
      title:
        '<h2 style="margin-bottom: 20px; font-weight: 600; text-align: left;">Message Centre</h2>',
      html: `
          <div style="text-align: left; padding: 0 5px; font-family: 'Segoe UI', sans-serif;">
  
            <label for="swal-message" style="display: block; font-weight: 600; margin-bottom: 4px;">Message</label>
            <textarea id="swal-message" placeholder="Enter Your Message"
                      style="width: 100%; border: 1px solid #aaa; padding: 6px; min-height: 100px; font-size: 14px;"></textarea>
          </div>
        `,
      showCancelButton: false,
      showConfirmButton: false,
      didOpen: () => {
        const container = Swal.getHtmlContainer();
        const footer = document.createElement("div");
        footer.style.display = "flex";
        footer.style.justifyContent = "center";
        footer.style.marginTop = "20px";
        footer.innerHTML = `
            <button id="custom-cancel" class="btn btn-outline-secondary" style="margin-right: 10px; padding: 8px 24px;">Cancel</button>
            <button id="custom-submit" class="btn btn-primary" style="padding: 8px 24px;">Submit</button>
          `;
        container?.appendChild(footer);

        // Cancel Button
        document.getElementById("custom-cancel")?.addEventListener("click", () => Swal.close());

        // Submit Button
        document.getElementById("custom-submit")?.addEventListener("click", () => {
          const messageInput = document.getElementById("swal-message") as HTMLTextAreaElement;
          const message = messageInput.value.trim();

          if (!message) {
            Swal.showValidationMessage("Message is required.");
            return;
          }

          const payload: Messagecenter = {
            messageContent: message,
          };

          const messageId = this.messageId;
          if (!messageId) {
            Swal.showValidationMessage("Message ID is missing or invalid.");
            return;
          }

          Swal.showLoading();
          this.messagecenterservice.addReply(messageId, payload).subscribe({
            next: () => {
              Swal.fire({
                title: "Success",
                text: "Your message has been sent.",
                icon: "success",
                timer: 3000,
                showConfirmButton: false,
              });
              this.router.navigate(["/admin/edit-messages"]);
            },
            error: () => {
              Swal.fire({
                title: "Error",
                text: "Failed to send message.",
                icon: "error",
                timer: 3000,
                showConfirmButton: false,
              });
            },
          });
        });
      },
    });
  }
}
