import { HeaderService } from "./../../../Services/header/header.service";
import { CommonModule } from "@angular/common";
import { Component, inject, Input, OnInit, signal } from "@angular/core";
import { MatToolbarModule } from "@angular/material/toolbar";
import { MatIconModule } from "@angular/material/icon";
import { MatInputModule } from "@angular/material/input";
import { FormsModule } from "@angular/forms";
import { CommanAlert } from "../../../commonFunctions";
import { APP_CONSTANTS } from "../../../constants";
import { TranslateModule, TranslateService } from "@ngx-translate/core";
import { NewsletterService } from "../../../Services/newsletter/newsletter.service";
import Swal from "sweetalert2";
import { Newsletter } from "../../../Model/newsletter/newsletter";
import { Messagecenter } from "../../../Model/messagecenter/messagecenter";
import { MessagecenterService } from "../../../Services/messagecenter/messagecenter.service";
import { Router, RouterModule } from "@angular/router";
import { AboutusService } from "../../../Services/aboutus.service";
import { AuthService } from "../../../Services/auth/auth.service";
import { HostListener } from "@angular/core";
import { SidebarComponent } from "../../sidebar/sidebar.component";
import { Menu } from "../../../Model/menu";
import { MenuService } from "../../../Services/menu.service";
@Component({
  selector: "app-top-header",
  standalone: true,
  imports: [
    CommonModule,
    MatToolbarModule,
    MatIconModule,
    MatInputModule,
    FormsModule,
    FormsModule,
    TranslateModule,
    RouterModule,
    SidebarComponent,
  ],
  templateUrl: "./top-header.component.html",
  styleUrl: "./top-header.component.css",
})
export class TopHeaderComponent implements OnInit {
  authToken: string | null = null;
  translate: TranslateService = inject(TranslateService);
  newsletterservice: NewsletterService = inject(NewsletterService);
  messagecenterservice: MessagecenterService = inject(MessagecenterService);
  router: Router = inject(Router);
  @Input() menus: Menu[] = [];
  @Input() submenuMap: { [menuId: number]: Menu[] } = {};
  openSubmenus: number[] = [];

  constructor(
    private headerService: HeaderService,
    private authService: AuthService,
    private menuService: MenuService,
  ) {}
  searchText: string = "";
  language: number = 1;
  baseUrl: string = APP_CONSTANTS.apiBaseUrl;
  header: {
    courtInfoId: number;
    logoPath: string;
    languageId: number;
    courtInfo: string;
  }[] = [
    {
      courtInfoId: 0,
      logoPath: "",
      languageId: 0,
      courtInfo: "",
    },
  ];

  menuOpen = false;
  isMobileView = false;

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });

    // ✅ Immediately check if token is available after refresh
    this.authToken = this.authService.getToken();

    this.language = parseInt(localStorage.getItem("language") || "1");
    this.changeLanguage(this.language);
    this.translate.use(APP_CONSTANTS.languageTypeString[this.language - 1]);
    this.checkScreenSize();

    this.menuService.getAllMenusSubMenus().subscribe(flatMenus => {
      // Filter menus by language
      const filteredMenus = flatMenus.filter((menu: Menu) => menu.languageId === this.language);
      this.menus = this.buildMenuTree(filteredMenus);
    });
  }

  @HostListener("window:resize", ["$event"])
  onResize(event: any) {
    this.checkScreenSize();
  }

  checkScreenSize() {
    this.isMobileView = window.innerWidth < 992;
    if (!this.isMobileView) {
      this.menuOpen = false;
    }
  }

  private buildMenuTree(flatMenus: Menu[]): Menu[] {
    const menuMap: { [id: number]: Menu } = {};
    const roots: Menu[] = [];

    // Initialize map
    flatMenus.forEach((menu: Menu) => {
      menu.children = [];
      menuMap[menu.menuId!] = menu;
    });

    // Build hierarchy
    flatMenus.forEach((menu: Menu) => {
      if (menu.parentMenuId) {
        menuMap[menu.parentMenuId]?.children?.push(menu);
      } else {
        roots.push(menu);
      }
    });

    // Sort recursively by displayOrder
    const sortMenus = (menus: Menu[]) => {
      menus.sort((a, b) => (a.displayOrder ?? 0) - (b.displayOrder ?? 0));
      menus.forEach(menu => {
        if (menu.children && menu.children.length > 0) {
          sortMenus(menu.children);
        }
      });
    };

    sortMenus(roots);

    return roots;
  }

  toggleMenu() {
    this.menuOpen = !this.menuOpen;
  }

  closeMenu(): void {
    this.menuOpen = false;
  }

  toggleSubmenu(menuId: number) {
    const index = this.openSubmenus.indexOf(menuId);
    if (index > -1) {
      this.openSubmenus.splice(index, 1); // Close submenu
    } else {
      this.openSubmenus.push(menuId); // Open submenu
    }
  }

  setLanguage(value: any) {
    if (typeof value === "string") {
      value = parseInt(value);
    }
    localStorage.setItem("language", JSON.stringify(value));
    this.changeLanguage(value);
    // window.location.reload();
    window.location.replace("/");
  }

  changeLanguage(languageId: number) {
    console.log({ languageId });
    this.headerService.getHeader().subscribe({
      next: response => {
        // this.header.set(response.filter((data: any) => data.languageId === this.language));
        console.log({ response });
        this.header = response.filter((data: any) => data.languageId === languageId);
        console.log({ header: this.header });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  showSubscribePopup() {
    this.menuOpen = false; // Close the menu if open

    Swal.fire({
      title: "Subscribe to Our Newsletter",
      html: `
        <p style="color:gray; font-size:14px;">Receive our latest news and updates</p>
        <input type="text" id="swal-name" class="swal2-input" placeholder="Enter Your Name">
        <input type="email" id="swal-email" class="swal2-input" placeholder="Enter Your EmailId">
      `,
      imageUrl: "https://cdn-icons-png.flaticon.com/512/561/561127.png",
      imageWidth: 100,
      showCancelButton: true,
      confirmButtonText: "Subscribe",
      cancelButtonText: "Close",
      focusConfirm: false,

      willOpen: () => {
        const emailInput = document.getElementById("swal-email") as HTMLInputElement;
        emailInput.addEventListener("input", function () {
          if (/^\s/.test(this.value)) {
            Swal.showValidationMessage("Email should not start with a space.");
          } else {
            Swal.resetValidationMessage(); // Clear error when corrected
          }
        });
      },

      preConfirm: () => {
        const nameInput = document.getElementById("swal-name") as HTMLInputElement;
        const emailInput = document.getElementById("swal-email") as HTMLInputElement;

        const name = nameInput.value.trim();
        const email = emailInput.value.trim();

        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        const nameRegex = /^[a-zA-Z\s]{2,50}$/;

        if (!name || !email) {
          Swal.showValidationMessage("Please enter both name and email.");
          return;
        }

        if (!nameRegex.test(name)) {
          Swal.showValidationMessage("Please enter a valid name (only letters, 2-50 characters).");
          return;
        }

        if (/^\s/.test(email)) {
          Swal.showValidationMessage("Email should not start with a space.");
          return;
        }

        if (!emailRegex.test(email)) {
          Swal.showValidationMessage("Please enter a valid email address.");
          return;
        }

        return { name, email };
      },
    }).then(result => {
      if (result.isConfirmed && result.value) {
        const { name, email } = result.value;

        const subscription: Newsletter = {
          name,
          email,
        };

        // Optional: Show a loading popup
        // Swal.fire({
        //   title: "Subscribing...",
        //   allowOutsideClick: false,
        //   didOpen: () => {
        //     Swal.showLoading();
        //   },
        // });

        this.newsletterservice.addSubscription(subscription).subscribe({
          next: res => {
            Swal.fire({
              title: "Subscribed!",
              text: "You have been added to our newsletter.",
              icon: "success",
              timer: 3000,
              showConfirmButton: false,
            });
          },
          error: err => {
            Swal.fire({
              title: "Already Subscribed!",
              text: err.error?.message || "You are already subscribed.",
              icon: "info",
              timer: 3000,
              showConfirmButton: false,
            });
          },
        });
      }
    });
  }

  showMessagePopup() {
    this.menuOpen = false; // Close the menu if open
    Swal.fire({
      title:
        '<h2 style="margin-bottom: 20px; font-weight: 600; text-align: left;">Message Centre</h2>',
      html: `
        <div style="text-align: left; padding: 0 5px; font-family: 'Segoe UI', sans-serif;">
          <label for="swal-name" style="display: block; font-weight: 600; margin-bottom: 4px;">Name</label>
          <input type="text" id="swal-name" placeholder="Enter Name"
                style="width: 100%; border: none; border-bottom: 1px solid #aaa; padding: 6px 2px; margin-bottom: 20px; font-size: 14px;" />
    
          <label for="swal-email" style="display: block; font-weight: 600; margin-bottom: 4px;">Email Id</label>
          <input type="email" id="swal-email" placeholder="Enter Email"
                style="width: 100%; border: none; border-bottom: 1px solid #aaa; padding: 6px 2px; margin-bottom: 20px; font-size: 14px;" />
    
          <label for="swal-message" style="display: block; font-weight: 600; margin-bottom: 4px;">Message</label>
          <textarea id="swal-message" placeholder="Enter Your Message"
                    style="width: 100%; border: 1px solid #aaa; padding: 6px; min-height: 100px; font-size: 14px;"></textarea>
        </div>
      `,
      showCancelButton: false,
      showConfirmButton: false,
      didOpen: () => {
        const container = Swal.getHtmlContainer();
        const footer = document.createElement("div");
        footer.style.display = "flex";
        footer.style.justifyContent = "center";
        footer.style.marginTop = "20px";
        footer.innerHTML = `
          <button id="custom-cancel" class="btn btn-outline-secondary" style="margin-right: 10px; padding: 8px 24px;">Cancel</button>
          <button id="custom-submit" class="btn btn-primary" style="padding: 8px 24px;">Submit</button>
        `;
        container?.appendChild(footer);

        // Cancel Button
        document.getElementById("custom-cancel")?.addEventListener("click", () => Swal.close());

        // Submit Button
        document.getElementById("custom-submit")?.addEventListener("click", () => {
          const nameInput = document.getElementById("swal-name") as HTMLInputElement;
          const emailInput = document.getElementById("swal-email") as HTMLInputElement;
          const messageInput = document.getElementById("swal-message") as HTMLTextAreaElement;

          const name = nameInput.value.trim();
          const email = emailInput.value.trim();
          const message = messageInput.value.trim();

          const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
          const nameRegex = /^[a-zA-Z\s]{2,50}$/;

          if (!name || !email || !message) {
            Swal.showValidationMessage("All fields are required.");
            return;
          }

          if (!nameRegex.test(name)) {
            Swal.showValidationMessage(
              "Name must be 2-50 letters only (no special characters or numbers).",
            );
            return;
          }

          if (/^\s/.test(email)) {
            Swal.showValidationMessage("Email should not start with a space.");
            return;
          }

          if (!emailRegex.test(email)) {
            Swal.showValidationMessage("Please enter a valid email address.");
            return;
          }

          const payload: Messagecenter = {
            name,
            email,
            messageContent: message,
          };

          // Show loading spinner
          Swal.showLoading();

          // Call the service
          this.messagecenterservice.addMessageCenter(payload).subscribe({
            next: () => {
              Swal.fire({
                title: "Success",
                text: "Your message has been sent.",
                icon: "success",
                timer: 3000, // 3 seconds timeout
                showConfirmButton: false,
              });
            },
            error: () => {
              Swal.fire({
                title: "Error",
                text: "Failed to send message.",
                icon: "error",
                timer: 3000, // 3 seconds timeout
                showConfirmButton: false,
              });
            },
          });
        });
      },
    });
  }

  logout() {
    this.authService.logout();
    this.router.navigate(["/"]).then(() => {
      window.location.reload();
    });
  }
}
