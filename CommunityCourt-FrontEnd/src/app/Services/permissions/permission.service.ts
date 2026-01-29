import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Permission } from "../../Model/Permissions/permission";
import { APP_CONSTANTS } from "../../constants";
import { Observable } from "rxjs";

@Injectable({
  providedIn: "root",
})
export class PermissionService {
  constructor(private http: HttpClient) {}

  // https://localhost:7173/api/Permission/GetPermissionByRoleIdAndModuleName?roleId=2&moduleName=About%20Us
  // https://localhost:7173/api/Permission/GetPermissionByRoleIdAndModuleName?moduleName=About%20Us

  getPermissionsByModuleAndRoleId(moduleName: string): Observable<Permission> {
    return this.http.get<Permission>(
      `${APP_CONSTANTS.apiUrls.permission}/GetPermissionByRoleIdAndModuleName?moduleName=${moduleName}`,
    );
  }
}
