import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from "@angular/forms";
import { Router } from "@angular/router";
import { HttpClient, HttpClientModule } from "@angular/common/http";
import { AuthService } from "../../../Services/auth/auth.service";
import { APP_CONSTANTS } from "../../../constants";

@Component({
  selector: "app-login",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, HttpClientModule],
  templateUrl: "./login.component.html",
  styleUrl: "./login.component.css",
})
export class LoginComponent {
  loginForm: FormGroup;
  loading = false;
  errorMessage = "";
  showPassword = false;

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private http: HttpClient,
    private authService: AuthService,
  ) {
    this.loginForm = this.fb.group({
      email: ["", [Validators.required, Validators.email]],
      password: [
        "",
        [
          Validators.required,
          Validators.minLength(6),
          Validators.pattern("^(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#$%^&*]).*$"),
        ],
      ],
      rememberMe: [false],
    });
    const rememberedEmail = localStorage.getItem("rememberedEmail");
    if (rememberedEmail) {
      this.loginForm.patchValue({ email: rememberedEmail, rememberme: true });
    }
  }

  onSubmit() {
    this.loginForm.markAllAsTouched();
    if (this.loginForm.invalid) return;

    this.loading = true;
    this.errorMessage = "";

    const credentials = this.loginForm.value;

    this.authService.login(credentials).subscribe({
      next: response => {
        this.authService.setAuthToken(response.token);

        //remember me
        if (credentials.rememberMe) {
          localStorage.setItem("rememberedEmail", credentials.email);
        } else {
          localStorage.removeItem("rememberedEmail");
        }

        // Navigate to dashboard
        this.router.navigate(["/"]).then(() => {
          window.location.reload();
        });
      },
      error: error => {
        this.errorMessage = "Invalid email or password.";
        console.error(error);
        this.loading = false;
      },
    });
  }

  navigateToForgot() {
    this.router.navigate(["/forgot-password"]);
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }
}
