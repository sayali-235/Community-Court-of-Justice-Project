import { Component, Input } from "@angular/core";
import { Role } from "../../../Model/user/role";
import { Router } from "@angular/router";
import { UserService } from "../../../Services/user/user.service";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";

@Component({
  selector: "app-managerolepermission",
  standalone: true,
  imports: [BackButtonComponent, AdminTableComponent],
  templateUrl: "./managerolepermission.component.html",
  styleUrl: "./managerolepermission.component.css",
})
export class ManagerolepermissionComponent {
  role: Role[] = [];
  constructor(
    private router: Router,
    private userService: UserService,
  ) {}

  headers = [{ key: "roleName", label: "Name" }];

  ngOnInit() {
    this.getAllRoles();
  }

  getAllRoles(): void {
    this.userService.getRoles().subscribe((role: Role[]) => {
      this.role = role;
    });
  }

  // navigateToAddUser(): void {
  //   this.router.navigate(["admin/add-user"]);
  // }
}
