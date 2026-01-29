import { Component } from "@angular/core";
import { CommonModule } from "@angular/common";
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from "@angular/forms";
import { Router, RouterModule } from "@angular/router";
import { AuthService } from "../../../Services/auth/auth.service";
@Component({
  selector: "app-forgot-password",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: "./forgot-password.component.html",
  styleUrl: "./forgot-password.component.css",
})
export class ForgotPasswordComponent {
  forgotPasswordForm: FormGroup;
  message: string = "";
  error: string = "";
  showOtp: boolean = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
  ) {
    this.forgotPasswordForm = this.fb.group({
      email: ["", [Validators.required, Validators.email]],
    });
  }

  onSubmit() {
    this.forgotPasswordForm.markAllAsTouched();
    if (this.forgotPasswordForm.invalid) return;

    const { email, otp } = this.forgotPasswordForm.getRawValue();

    if (!this.showOtp) {
      // Step 1: Send OTP
      this.authService.forgotPassword(email).subscribe({
        next: (res: any) => {
          this.message = res.message;
          this.error = "";

          if (res.message && res.message.includes("OTP")) {
            this.showOtp = true;

            this.forgotPasswordForm.get("email")?.disable();

            if (!this.forgotPasswordForm.contains("otp")) {
              this.forgotPasswordForm.addControl("otp", this.fb.control("", Validators.required));
            }
          }
        },
        error: err => {
          this.error = err.error || "Something went wrong";
          this.message = "";
        },
      });
    } else {
      // Step 2: Confirm OTP
      this.authService.confirmOtp(email, otp).subscribe({
        next: (res: string) => {
          console.log("Success response:", res);
          this.message = res;
          this.error = "";
          setTimeout(
            () =>
              this.router.navigate(["/reset-password"], {
                state: { email, otp },
              }),
            3000,
          );
        },
        error: err => {
          this.error = err.error || "Invalid OTP";
          this.message = "";
        },
      });
    }
  }
}
