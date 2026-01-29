import { Component } from "@angular/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { ActivatedRoute, Router } from "@angular/router";
import { EmailtemplateService } from "../../../Services/emailtemplate/emailtemplate.service";
import { Emailtemplate } from "../../../Model/emailtemplate/emailtemplate";
import { CommanAlert } from "../../../commonFunctions";
import { APP_CONSTANTS } from "../../../constants";
import Swal from "sweetalert2";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { TextEditorComponent } from "../../../shared/text-editor/text-editor.component";

@Component({
  selector: "app-updatetemplate",
  standalone: true,
  imports: [BackButtonComponent, FormsModule, CommonModule, TextEditorComponent],
  templateUrl: "./updatetemplate.component.html",
  styleUrl: "./updatetemplate.component.css",
})
export class UpdatetemplateComponent {
  searchedcontent?: Emailtemplate;
  tempdata: any;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private emailservice: EmailtemplateService,
  ) {}

  ngOnInit() {
    // Fetch content directly from query param
    this.route.queryParams.subscribe(params => {
      console.log("Query params:", params);
      const id = params["id"];
      if (id) {
        this.getTempById(+id); // '+' converts to number
      }
    });

    this.emailservice.getAllTemplates().subscribe({
      next: data => {
        this.tempdata = data;
        console.log({ data: this.tempdata });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  getTempById(id: number): void {
    this.emailservice.getTempById(id).subscribe({
      next: (category: Emailtemplate) => {
        this.searchedcontent = category;
        console.log("Loaded content:", this.searchedcontent);
      },
      error: err => {
        console.error("Failed to load content:", err);
        Swal.fire("Error", "Failed to load content", "error");
      },
    });
  }

  updateTemplate(templateForm: NgForm): void {
    if (!this.searchedcontent || templateForm.invalid) {
      return;
    }

    this.emailservice.updateTemp(this.searchedcontent).subscribe(
      res => {
        Swal.fire({
          title: "Success",
          text: "Updated Successfully!",
          icon: "success",
          timer: 3000, // Auto-close after 3 seconds
          showConfirmButton: false, // Hides the OK button
          timerProgressBar: false, // Hides the progress bar
        }).then(() => {
          templateForm.reset();
          this.router.navigate(["/admin/edit-template"]);
          this.searchedcontent = undefined;
        });
      },
      error => {
        Swal.fire({
          title: "Error",
          text: "Update failed",
          icon: "error",
          timer: 3000,
          showConfirmButton: false,
          timerProgressBar: false,
        });
      },
    );
  }

  updateContentFromEditor(html: string): void {
    if (this.searchedcontent) {
      this.searchedcontent.body = html;
    }
  }
}
