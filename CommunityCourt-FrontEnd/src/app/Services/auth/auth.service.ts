import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { BehaviorSubject, Observable } from "rxjs";
import { APP_CONSTANTS } from "../../constants";

@Injectable({
  providedIn: "root",
})
export class AuthService {
  private authTokenSubject = new BehaviorSubject<string | null>(null); // Global state
  authToken$ = this.authTokenSubject.asObservable(); // Expose as Observable

  constructor(private http: HttpClient) {
    this.loadTokenFromLocalstorage(); // Load token on service init
  }

  isLoggedIn(): boolean {
    let localStorageToken = localStorage.getItem(APP_CONSTANTS.TOKEN_KEY) || "";
    return localStorageToken === "" ? false : true;
  }

  login(credentials: any): Observable<any> {
    localStorage.setItem("language", "1");
    return this.http.post<{ token: string }>(`${APP_CONSTANTS.apiUrls.loginUrl}`, credentials);
  }

  getToken(): string | null {
    return this.authTokenSubject.value;
  }

  logout(): void {
    this.authTokenSubject.next(null);
    localStorage.setItem("language", "1");
    localStorage.removeItem(APP_CONSTANTS.TOKEN_KEY);
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  setAuthToken(token: string) {
    localStorage.setItem(APP_CONSTANTS.TOKEN_KEY, token);
    this.authTokenSubject.next(token);
  }

  //forgot password
  forgotPassword(email: string): Observable<any> {
    return this.http.post(`${APP_CONSTANTS.apiUrls.forgotPasswordUrl}`, { email });
  }

  confirmOtp(email: string, otp: string): Observable<any> {
    return this.http.post(
      `${APP_CONSTANTS.apiUrls.confirmOtpUrl}`,
      { email, otp },
      { responseType: "text" },
    );
  }

  //reset password
  resetPassword(data: any): Observable<any> {
    return this.http.post(`${APP_CONSTANTS.apiUrls.resetPasswordUrl}`, data);
  }

  // Load token from cookies (on page refresh)
  private loadTokenFromLocalstorage(): void {
    const savedToken = localStorage.getItem(APP_CONSTANTS.TOKEN_KEY);
    if (savedToken) {
      this.authTokenSubject.next(savedToken);
    }
  }
}
