import { Component } from "@angular/core";
import { Language } from "../../../Model/language";
import { LanguageService } from "../../../Services/language.service";
import { CommonModule, Location } from "@angular/common";
import { Menu } from "../../../Model/menu";
import { MenuService } from "../../../Services/menu.service";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { ActivatedRoute } from "@angular/router";
import Swal from "sweetalert2";
import { FormsModule, NgForm } from "@angular/forms";

@Component({
  selector: "app-addmenu",
  standalone: true,
  imports: [CommonModule, FormsModule, BackButtonComponent],
  templateUrl: "./addmenu.component.html",
  styleUrl: "./addmenu.component.css",
})
export class AddmenuComponent {
  languageList: Language[] = [];
  newMenu: Menu = new Menu();
  parentMenuId: number | undefined;

  pageTitle: string = "Add Menu";

  constructor(
    private menuservice: MenuService,
    private languageservice: LanguageService,
    private route: ActivatedRoute,
    private location: Location,
  ) {}

  ngOnInit(): void {
    this.languageservice.getLanguages().subscribe(languages => {
      this.languageList = languages;
    });

    this.route.queryParams.subscribe(params => {
      const id = params["parentMenuId"];
      this.parentMenuId = id !== undefined && id !== null && id !== "null" ? +id : undefined;
      this.newMenu.parentMenuId = this.parentMenuId;

      this.pageTitle = this.parentMenuId ? "Add Submenu" : "Add Menu";

      if (this.parentMenuId) {
        this.menuservice.getMenuById(this.parentMenuId).subscribe(parent => {
          if (parent?.languageId !== undefined && parent.languageId !== null) {
            this.newMenu.languageId = parent.languageId;
          }
        });
      }
    });
  }

  addMenu(addform: NgForm): void {
    if (addform.invalid) {
      Object.values(addform.controls).forEach(control => control.markAsTouched());
      return;
    }

    this.newMenu.parentMenuId = this.parentMenuId;

    this.menuservice.addMenu(this.newMenu).subscribe({
      next: () => {
        Swal.fire({
          icon: "success",
          title: "Success!",
          text: "Menu added successfully.",
          timer: 3000,
          showConfirmButton: false,
        }).then(() => {
          this.location.back();
        });

        addform.resetForm();
      },
      error: err => {
        console.error("Failed to add menu", err);
        Swal.fire({
          icon: "error",
          title: "Error!",
          text: "Failed to add menu. Please try again.",
          timer: 3000,
          showConfirmButton: false,
        });
      },
    });
  }

  getLanguageNameById(id: number | string): string {
    const lang = this.languageList.find(l => l.id === +id); // +id ensures numeric match
    return typeof lang?.name === "string" ? lang.name : "Unknown";
  }
}
