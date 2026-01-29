import { Component } from "@angular/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { CommonModule } from "@angular/common";
import { FormsModule, NgForm } from "@angular/forms";
import Swal from "sweetalert2";
import { User } from "../../../Model/user/user";
import { Router } from "@angular/router";
import { UserService } from "../../../Services/user/user.service";
import { Role } from "../../../Model/user/role";

@Component({
  selector: "app-adduser",
  standalone: true,
  imports: [BackButtonComponent, CommonModule, FormsModule],
  templateUrl: "./adduser.component.html",
  styleUrl: "./adduser.component.css",
})
export class AdduserComponent {
  newuser: User = new User();
  user?: User[];
  roles?: Role[];
  constructor(
    private router: Router,
    private userService: UserService,
  ) {}

  ngOnInit() {
    this.getRoles();
  }

  getRoles(): void {
    this.userService.getRoles().subscribe((roles: Role[]) => {
      this.roles = roles;
    });
  }

  addUser(form: NgForm) {
    if (form.invalid) {
      // This triggers validation messages
      form.control.markAllAsTouched();
      return;
    }
    if (form.valid) {
      this.userService.addUser(this.newuser).subscribe({
        next: data => {
          this.user?.push(data);
          form.reset();
          Swal.fire({
            title: "Success!",
            text: "User added successfully.",
            icon: "success",
            timer: 3000,
            showConfirmButton: false,
          }).then(() => {
            this.router.navigate(["/admin/getall-user"]);
          });
        },
        error: err => {
          console.error("Failed to add User:", err);
          Swal.fire({
            title: "Error!",
            text: "Failed to add User. Please try again.",
            icon: "error",
            timer: 3000,
            showConfirmButton: false,
          });
        },
      });
    } else {
      Swal.fire({
        title: "Validation Error",
        text: "Please fill in all required fields before submitting.",
        icon: "warning",
        timer: 3000,
        showConfirmButton: false,
      });
    }
  }
}
