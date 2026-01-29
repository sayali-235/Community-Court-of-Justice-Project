import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable, of } from "rxjs";
import { tap } from "rxjs/operators";
import { Menu } from "../Model/menu";
import { APP_CONSTANTS } from "../constants";

@Injectable({
  providedIn: "root",
})
export class MenuService {
  private menusCache: { [lan: number]: Menu[] } = {};
  private submenusCache: { [parentId: number]: Menu[] } = {};
  private allMenusSubMenusCache: any | null = null;

  constructor(private http: HttpClient) {}

  getMenus(lan: number): Observable<Menu[]> {
    if (this.menusCache[lan]) {
      return of(this.menusCache[lan]);
    }
    return this.http
      .get<Menu[]>(`${APP_CONSTANTS.apiUrls.menus}/getAllMenus?lan=${lan}`)
      .pipe(tap(data => (this.menusCache[lan] = data)));
  }

  getSubMenus(parentId: number): Observable<Menu[]> {
    if (this.submenusCache[parentId]) {
      return of(this.submenusCache[parentId]);
    }
    return this.http
      .get<Menu[]>(`${APP_CONSTANTS.apiUrls.menus}/getSubMenuByMenuId/${parentId}`)
      .pipe(tap(data => (this.submenusCache[parentId] = data)));
  }

  getAllMenusSubMenus(): Observable<any> {
    if (this.allMenusSubMenusCache) {
      return of(this.allMenusSubMenusCache);
    }
    return this.http
      .get<any>(`${APP_CONSTANTS.apiUrls.menus}/GetAllMenusView`)
      .pipe(tap(data => (this.allMenusSubMenusCache = data)));
  }

  // https://localhost:7173/api/Menu/GetAllMenusView
  getAllMenusSubMenusNew(searchParam: string): Observable<any> {
    return this.http.get<any>(
      `${APP_CONSTANTS.apiUrls.menus}/GetAllMenuSubMenu${searchParam !== "" ? `?${searchParam}` : ""}`,
    );
  }

  addMenu(menu: Menu): Observable<Menu> {
    return this.http.post<Menu>(`${APP_CONSTANTS.apiUrls.menus}`, menu);
  }

  getMenuById(id: number): Observable<Menu> {
    return this.http.get<Menu>(`${APP_CONSTANTS.apiUrls.menus}/GetMenuByMenuId?menuId=${id}`);
  }

  updateMenu(menu: Menu): Observable<Menu> {
    return this.http.put<Menu>(`${APP_CONSTANTS.apiUrls.menus}?menuId=${menu.menuId}`, menu);
  }

  deleteMenu(menuId: number): Observable<void> {
    return this.http.delete<void>(`${APP_CONSTANTS.apiUrls.menus}?menuId=${menuId}`);
  }

  // Optional: Clear cache method
  clearCache(): void {
    this.menusCache = {};
    this.submenusCache = {};
    this.allMenusSubMenusCache = null;
  }
}
