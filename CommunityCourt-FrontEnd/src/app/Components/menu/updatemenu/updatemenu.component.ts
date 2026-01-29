import { Component, OnInit } from "@angular/core";
import { NgForm, FormsModule } from "@angular/forms";
import { CommonModule, Location } from "@angular/common";
import { ActivatedRoute } from "@angular/router";
import Swal from "sweetalert2";
import { Menu } from "../../../Model/menu";
import { Language } from "../../../Model/language";
import { MenuService } from "../../../Services/menu.service";
import { LanguageService } from "../../../Services/language.service";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";

@Component({
  selector: "app-updatemenu",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent],
  templateUrl: "./updatemenu.component.html",
  styleUrl: "./updatemenu.component.css",
})
export class UpdatemenuComponent implements OnInit {
  menus: Menu[] = [];
  languageList: Language[] = [];
  searchedMenu?: Menu;
  language: number = 1;
  searchId: number = 0;
  formSubmitted = false;

  constructor(
    private menuService: MenuService,
    private languageService: LanguageService,
    private route: ActivatedRoute,
    private location: Location,
  ) {}

  ngOnInit(): void {
    this.language = parseInt(localStorage.getItem("language") || "1");
    this.getAllLanguages();
    this.loadMenus();

    this.route.queryParams.subscribe(params => {
      const id = params["menuId"] || params["id"]; // ✅ fallback to "id"
      if (id) {
        this.searchId = +id;
        this.getMenuByMenuId();
      } else {
        console.warn("No menu ID found in query params");
      }
    });
  }

  getAllLanguages(): void {
    this.languageService.getLanguages().subscribe(languages => {
      this.languageList = languages;
    });
  }

  loadMenus(): void {
    this.menuService.getMenus(this.language).subscribe(menus => {
      this.menus = menus;
    });
  }

  getMenuByMenuId(): void {
    if (!this.searchId) return;
    this.menuService.getMenuById(this.searchId).subscribe({
      next: menu => {
        this.searchedMenu = menu;
        console.log("searedched menu", this.searchedMenu);
      },
      error: err => {
        Swal.fire("Error", "Menu not found", "error");
        console.error(err);
      },
    });
  }

  updateMenu(form: NgForm): void {
    this.formSubmitted = true;

    if (form.invalid || !this.searchedMenu) {
      Swal.fire("Error", "Form is invalid or no menu loaded", "error");
      return;
    }

    this.menuService.updateMenu(this.searchedMenu).subscribe({
      next: () => {
        Swal.fire({
          icon: "success",
          title: "Success!",
          text: "Menu Updated successfully.",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          form.reset();
          this.searchedMenu = undefined;
          this.location.back();
        });
      },
      error: err => {
        Swal.fire({
          icon: "error",
          title: "Error!",
          text: "Failed to update menu. Please try again.",
          timer: 3000,
          showConfirmButton: false,
        });
        console.error(err);
      },
    });
  }

  getLanguageNameById(id?: number): string {
    if (id === undefined || id === null) {
      return "Unknown";
    }
    const lang = this.languageList.find(l => l.id === id);
    return lang?.name ?? "Unknown";
  }
}
