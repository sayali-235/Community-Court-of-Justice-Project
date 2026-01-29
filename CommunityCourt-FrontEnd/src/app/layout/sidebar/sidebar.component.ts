import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { MatIconModule } from "@angular/material/icon";
import { Router, RouterModule } from "@angular/router";
import { Menu } from "../../Model/menu";
import { MenuService } from "../../Services/menu.service";

@Component({
  selector: "app-sidebar",
  standalone: true,
  imports: [CommonModule, MatIconModule, RouterModule],
  templateUrl: "./sidebar.component.html",
  styleUrl: "./sidebar.component.css",
})
export class SidebarComponent implements OnInit {
  menus: Menu[] = [];
  isDropdownOpen: { [menuId: number]: boolean } = {};
  staticDropdownOpen: { [key: string]: boolean } = {};

  staticSidebarMenus = [
    {
      title: "Manage Header",
      isDropdown: false,
      pageUrl: "/admin/manage-header/list",
      param: "",
      children: [],
    },
    {
      title: "Manage Footer",
      isDropdown: true,
      pageUrl: "",
      param: "",
      children: [
        {
          title: "Contact Information",
          pageUrl: "/admin/manage-footer/list",
          param: "contact-information",
        },
        { title: "Vacancies", pageUrl: "/admin/manage-footer/list", param: "vacancies" },
        {
          title: "Invitations to tenders",
          pageUrl: "/admin/manage-footer/list",
          param: "invitations-to-tenders",
        },
        { title: "Quick Links", pageUrl: "/admin/manage-footer/list", param: "quick-links" },
        { title: "Legal", pageUrl: "/admin/manage-footer/list", param: "legal" },
      ],
    },
  ];

  staticSubmenus = {
    staticMenu1: [
      { title: "Manage Logs", url: "/admin/edit-logs" },
      { title: "Manage Subscribers", url: "/admin/edit-subscription" },
      { title: "Manage Template", url: "/admin/edit-template" },
    ],
    staticMenu2: [
      { title: "Manage Messages", url: "/admin/edit-messages" },
      { title: "View Replies", url: "/admin/view-replies" },
    ],
    staticMenu3: [
      { title: "Add User", url: "/admin/add-user" },
      { title: "Get Users", url: "/admin/getall-user" },
      { title: "Manage Role Permission", url: "/admin/managerolepermission" },
    ],
  };

  constructor(
    private menuService: MenuService,
    private router: Router,
  ) {}
  ngOnInit(): void {
    const language = parseInt(localStorage.getItem("language") || "1");
    this.menuService.getAllMenusSubMenus().subscribe((data: Menu[]) => {
      const filteredMenus = data.filter((menu: Menu) => menu.languageId === language);
      this.menus = this.buildMenuTree(filteredMenus);
    });
  }

  buildMenuTree(flatMenus: Menu[]): Menu[] {
    const menuMap: { [id: number]: Menu } = {};
    const roots: Menu[] = [];

    flatMenus.forEach(menu => {
      menu.children = [];
      menuMap[menu.menuId!] = menu;
    });

    flatMenus.forEach(menu => {
      if (menu.parentMenuId) {
        menuMap[menu.parentMenuId]?.children?.push(menu);
      } else {
        roots.push(menu);
      }
    });

    return roots;
  }

  toggleDropdown(menuId: number) {
    this.isDropdownOpen[menuId] = !this.isDropdownOpen[menuId];
  }

  toggleStaticDropdown(menuKey: number | string) {
    this.staticDropdownOpen[menuKey] = !this.staticDropdownOpen[menuKey];
  }
}
