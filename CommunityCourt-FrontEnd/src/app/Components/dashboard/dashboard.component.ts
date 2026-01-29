import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { jwtDecode } from "jwt-decode";
import { Router } from "@angular/router";
@Component({
  selector: "app-dashboard",
  standalone: true,
  imports: [CommonModule],
  templateUrl: "./dashboard.component.html",
  styleUrl: "./dashboard.component.css",
})
export class DashboardComponent implements OnInit {
  adminEmail = "";
  adminName = "";
  adminRole = "";

  constructor(private router: Router) {}
  ngOnInit() {
    const token = localStorage.getItem("token");
    if (token) {
      try {
        const decoded: any = jwtDecode(token);
        this.adminEmail =
          decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"];
        this.adminName = decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"];
        this.adminRole = decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
      } catch (err) {
        console.error("Invalid token:", err);
      }
    }
  }

  logout() {
    localStorage.removeItem("token");
    this.router.navigate(["/login"]);
  }
}
