import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { AuthService } from "../Services/auth/auth.service";

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // console.log({ route: route });
  // console.log({ "route.routeConfig": route.routeConfig });

  if (authService.isLoggedIn() && route.routeConfig?.path !== "login") {
    return true;
  } else if (!authService.isLoggedIn() && route.routeConfig?.path === "login") {
    return true;
  } else {
    router.navigate(["/"]);
    return false;
  }
};
