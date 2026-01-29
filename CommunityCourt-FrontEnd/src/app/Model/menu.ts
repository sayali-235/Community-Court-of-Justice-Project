export class Menu {
  menuId?: number;
  parentMenuId?: number;
  title?: string;
  pageUrl?: string;
  adminPageUrl?: string;
  displayOrder?: number;
  languageId?: number;
  hasSubmenu?: boolean;
  children?: Menu[];
}
