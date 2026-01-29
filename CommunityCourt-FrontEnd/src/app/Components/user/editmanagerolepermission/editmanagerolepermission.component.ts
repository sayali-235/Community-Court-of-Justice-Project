import { Component } from "@angular/core";
import { Role } from "../../../Model/user/role";
import { ActivatedRoute, Router } from "@angular/router";
import { Permission } from "../../../Model/user/permission";
import { UserService } from "../../../Services/user/user.service";
import { CommanAlert } from "../../../commonFunctions";
import { APP_CONSTANTS } from "../../../constants";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";

@Component({
  selector: "app-editmanagerolepermission",
  standalone: true,
  imports: [FormsModule, CommonModule, BackButtonComponent],
  templateUrl: "./editmanagerolepermission.component.html",
  styleUrl: "./editmanagerolepermission.component.css",
})
export class EditmanagerolepermissionComponent {
  searchedcontent?: Permission;
  permissions: Permission[] = [];
  getidok?: number;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private userservice: UserService,
  ) {}

  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      const id = +params["roleId"]; // convert to number
      this.getidok = id;
      console.log("Role ID from query params:", id);

      // ✅ Now that roleId is available, fetch permissions
      this.userservice.getPermissions().subscribe({
        next: data => {
          console.log("All permissions received:", data);

          // ✅ filter only when roleId is known
          this.permissions = (data || []).filter((p: Permission) => p.roleId === this.getidok);

          console.log("Filtered permissions:", this.permissions);
        },
        error: error => {
          CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
          console.error(error);
        },
      });
    });
  }

  // ngOnInit() {
  //   // Fetch content directly from query param
  //   this.route.queryParams.subscribe(params => {
  //     console.log("Query params:", params);
  //     const id = params["roleId"];
  //     this.getidok = id;
  //     console.log(id);
  //   });

  //   this.userservice.getPermissions().subscribe({
  //     next: data => {
  //       this.permissions = data.filter((p: Permission) => p.roleId === this.getidok);
  //       console.log({ filteredPermissions: this.permissions });
  //     },
  //     error: error => {
  //       CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
  //       console.error(error);
  //     },
  //   });
  // }

  submitPermissions() {
    const payload = this.permissions.map(
      ({ permissionId, moduleName, isView, isAdd, isUpdate, isDelete }) => ({
        permissionId,
        moduleName,
        isView,
        isAdd,
        isUpdate,
        isDelete,
      }),
    );
    this.userservice.updatePermissions(payload).subscribe({
      next: () => {
        CommanAlert("Permissions updated successfully!", APP_CONSTANTS.alertTypes.success);
        this.router.navigate(["/admin/managerolepermission"]);
      },
      error: error => {
        CommanAlert("Failed to update permissions.", APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });

    console.log("Submitting:", payload);
  }

  // getTempById(id: number): void {
  //   this.emailservice.getTempById(id).subscribe({
  //     next: (category: Emailtemplate) => {
  //       this.searchedcontent = category;
  //       console.log("Loaded content:", this.searchedcontent);
  //     },
  //     error: err => {
  //       console.error("Failed to load content:", err);
  //       Swal.fire("Error", "Failed to load content", "error");
  //     },
  //   });
  // }

  // updateTemplate(templateForm: NgForm): void {
  //   if (!this.searchedcontent || templateForm.invalid) {
  //     return;
  //   }

  //   this.emailservice.updateTemp(this.searchedcontent).subscribe(
  //     res => {
  //       Swal.fire({
  //         title: "Success",
  //         text: "Updated Successfully!",
  //         icon: "success",
  //         timer: 3000, // Auto-close after 3 seconds
  //         showConfirmButton: false, // Hides the OK button
  //         timerProgressBar: false, // Hides the progress bar
  //       }).then(() => {
  //         templateForm.reset();
  //         this.router.navigate(["/admin/edit-template"]);
  //         this.searchedcontent = undefined;
  //       });
  //     },
  //     error => {
  //       Swal.fire({
  //         title: "Error",
  //         text: "Update failed",
  //         icon: "error",
  //         timer: 3000,
  //         showConfirmButton: false,
  //         timerProgressBar: false,
  //       });
  //     },
  //   );
  // }

  // updateContentFromEditor(html: string): void {
  //   if (this.searchedcontent) {
  //     this.searchedcontent.body = html;
  //   }
  // }
}
