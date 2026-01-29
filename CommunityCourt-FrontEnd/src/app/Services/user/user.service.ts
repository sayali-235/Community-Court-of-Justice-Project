import { Injectable } from "@angular/core";
import { User } from "../../Model/user/user";
import { Observable } from "rxjs";
import { HttpClient } from "@angular/common/http";
import { APP_CONSTANTS } from "../../constants";
import { Role } from "../../Model/user/role";
import { Permission } from "../../Model/user/permission";

@Injectable({
  providedIn: "root",
})
export class UserService {
  constructor(private http: HttpClient) {}

  addUser(user: User): Observable<User> {
    return this.http.post<User>(`${APP_CONSTANTS.apiUrls.user}`, user);
  }

  getUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${APP_CONSTANTS.apiUrls.user}`);
  }

  getRoles(): Observable<Role[]> {
    return this.http.get<Role[]>(`${APP_CONSTANTS.apiUrls.role}/GetAllRoles`);
  }

  getPermissions(): Observable<Permission[]> {
    return this.http.get<Permission[]>(`${APP_CONSTANTS.apiUrls.permission}/GetAllPermissions`);
  }

  updatePermissions(payload: Permission[]): Observable<Permission[]> {
    return this.http.put<Permission[]>(
      `${APP_CONSTANTS.apiUrls.permission}/UpdatePermission`,
      payload,
    );
  }
}
