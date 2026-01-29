import { Component } from "@angular/core";
import { BackButtonComponent } from "../back-button/back-button.component";

@Component({
  selector: "app-common-add-form",
  standalone: true,
  imports: [BackButtonComponent],
  templateUrl: "./common-add-form.component.html",
  styleUrl: "./common-add-form.component.css",
})
export class CommonAddFormComponent {}
