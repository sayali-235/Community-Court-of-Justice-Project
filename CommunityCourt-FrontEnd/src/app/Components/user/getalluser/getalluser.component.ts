import { Component } from "@angular/core";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { User } from "../../../Model/user/user";
import { Router } from "@angular/router";
import { UserService } from "../../../Services/user/user.service";

@Component({
  selector: "app-getalluser",
  standalone: true,
  imports: [BackButtonComponent, AdminTableComponent],
  templateUrl: "./getalluser.component.html",
  styleUrl: "./getalluser.component.css",
})
export class GetalluserComponent {
  user: User[] = [];
  constructor(
    private router: Router,
    private userService: UserService,
  ) {}

  headers = [
    { key: "userName", label: "Name" },
    { key: "email", label: "Email" },
  ];

  ngOnInit() {
    this.getAllUsers();
  }

  getAllUsers(): void {
    this.userService.getUsers().subscribe((users: User[]) => {
      this.user = users;
    });
  }

  navigateToAddUser(): void {
    this.router.navigate(["admin/add-user"]);
  }
}
