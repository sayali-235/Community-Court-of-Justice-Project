import { Component } from "@angular/core";
import { CommonModule } from "@angular/common";
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from "@angular/forms";
import { Router } from "@angular/router";
import { AuthService } from "../../../Services/auth/auth.service";

@Component({
  selector: "app-reset-password",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: "./reset-password.component.html",
  styleUrl: "./reset-password.component.css",
})
export class ResetPasswordComponent {
  resetForm: FormGroup;
  message: string = "";
  error: string = "";
  showNewPassword = false;
  showConfirmPassword = false;

  constructor(
    private fb: FormBuilder,
    private authservice: AuthService,
    private router: Router,
  ) {
    const state = this.router.getCurrentNavigation()?.extras.state as {
      email: string;
      otp: string;
    };
    this.resetForm = this.fb.group(
      {
        email: [
          { value: state?.email || "", disabled: true },
          [Validators.required, Validators.email],
        ],
        otp: [
          { value: state?.otp || "", disabled: true },
          [Validators.required, Validators.pattern(/^\d{6}$/)],
        ],
        newPassword: [
          "",
          [
            Validators.required,
            Validators.minLength(6),
            Validators.pattern(
              /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*])[A-Za-z\d!@#$%^&*]{6,}$/,
            ),
          ],
        ],
        confirmPassword: ["", [Validators.required]],
      },
      { validators: this.passwordMatchValidator },
    );
  }

  passwordMatchValidator(form: FormGroup) {
    const password = form.get("newPassword")?.value;
    const confirmPassword = form.get("confirmPassword")?.value;

    if (password && confirmPassword && password !== confirmPassword) {
      return { mismatch: true };
    }
    return null;
  }

  onSubmit() {
    this.resetForm.markAllAsTouched();
    if (this.resetForm.valid) {
      const formData = this.resetForm.getRawValue();
      this.authservice.resetPassword(formData).subscribe({
        next: (res: any) => {
          this.message = res.message;
          this.error = "";
          setTimeout(() => this.router.navigate(["/login"]), 3000);
        },
        error: err => {
          this.error = err.error || "Something went wrong";
          this.message = "";
        },
      });
    }
  }
  toggleNewPasswordVisibility() {
    this.showNewPassword = !this.showNewPassword;
  }
  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }
}
