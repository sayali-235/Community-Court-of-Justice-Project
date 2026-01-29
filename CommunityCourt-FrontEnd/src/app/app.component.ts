import { Component, inject, OnInit } from "@angular/core";
import { NavigationEnd, Router, RouterOutlet } from "@angular/router";
import { FileComponent } from "./Components/file/file.component";
import { MultimediaComponent } from "./Components/multimedia/multimedia.component";
import { TranslateModule, TranslateService } from "@ngx-translate/core";
import { NavbarComponent } from "./layout/header/navbar/navbar.component";
import { AboutusComponent } from "./Components/aboutus/aboutus.component";
import { AddaboutusComponent } from "./Components/addaboutus/addaboutus.component";
import { SidebarComponent } from "./layout/sidebar/sidebar.component";
import { UpdateaboutusComponent } from "./Components/updateaboutus/updateaboutus.component";
import { CommonModule } from "@angular/common";
import { FooterComponent } from "./layout/footer/footer/footer.component";
import { AuthService } from "./Services/auth/auth.service";
import { filter } from "rxjs";
import { HomepageComponent } from "./Components/homepage/homepage.component";
import { PressreleasesComponent } from "./Components/pressreleases/pressreleases.component";
import { MultimediadashboardComponent } from "./Components/multimediadashboard/multimediadashboard.component";

@Component({
  selector: "app-root",
  standalone: true,
  imports: [
    RouterOutlet,
    FileComponent,
    MultimediaComponent,
    TranslateModule,
    NavbarComponent,
    AboutusComponent,
    AddaboutusComponent,
    SidebarComponent,
    UpdateaboutusComponent,
    CommonModule,
    FooterComponent,
    HomepageComponent,
    PressreleasesComponent,
    MultimediadashboardComponent,
  ],

  templateUrl: "./app.component.html",
  styleUrl: "./app.component.css",
})
export class AppComponent implements OnInit {
  translate: TranslateService = inject(TranslateService);
  authToken: string | null = null;
  url: string = window.location.href;
  isAdminRoute: boolean = false;

  constructor(
    private authService: AuthService,
    private router: Router,
  ) {
    this.router.events.subscribe(() => {
      this.isAdminRoute = this.router.url.startsWith("/admin");
    });

    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe((event: NavigationEnd) => {
        this.url = event.urlAfterRedirects;
        console.log("Updated URL:", this.url);
      });
  }

  ngOnInit() {
    // ✅ Subscribe in ngOnInit() to ensure authToken is set correctly
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    // ✅ Immediately check if token is available after refresh
    this.authToken = this.authService.getToken();
  }

  tranlate(lang: string) {
    this.translate.use(lang);
  }
}
