// Here we are defning our constants variable which is required for our app.

import { environment } from "../environments/environment";

// const apiBaseUrl = "https://localhost:7173"; // Application base url
const apiBaseUrl = environment.baseUrl; // Application base url

const apiUrls = {
  sampleUrl: `${apiBaseUrl}/sample`, // defining api endpoint
  getHeaderUrl: `${apiBaseUrl}/api/Header`,
  deleteHeader: `${apiBaseUrl}/api/Header`,
  loginUrl: `${apiBaseUrl}/api/Login/login`,
  forgotPasswordUrl: `${apiBaseUrl}/api/Password/forgot-password`,
  confirmOtpUrl: `${apiBaseUrl}/api/Password/confirm-otp`,
  resetPasswordUrl: `${apiBaseUrl}/api/Password/reset-password`,
  aboutusUrl: `${apiBaseUrl}/api/AboutUs`,
  newsLetterSubscription: `${apiBaseUrl}/api/NewsLetterSubscription`,
  newsletterlogs: `${apiBaseUrl}/api/NewsLetterLogging`,
  emailtemplate: `${apiBaseUrl}/api/EmailTemplate`,
  messageCenter: `${apiBaseUrl}/api/MessageCenter`,
  file: `${apiBaseUrl}/api/File`,
  fileBase: `${apiBaseUrl}`,
  language: `${apiBaseUrl}/api/Language`,
  menus: `${apiBaseUrl}/api/Menu`,
  footer: `${apiBaseUrl}/api/Footer`,
  banner: `${apiBaseUrl}/api/Home`,
  newsAndUpdates: `${apiBaseUrl}/api/NewsAndUpdates`,
  cases: `${apiBaseUrl}/api/Case`,
  welcomecontent: `${apiBaseUrl}/api/Home/WelcomeContent`,
  faqUrl: `${apiBaseUrl}/api/Header`,
  multimedia: `${apiBaseUrl}/api/Multimedia`,
  browseCases: `${apiBaseUrl}/api/BrowseCase`,
  newsLetterSearchAPI: `${apiBaseUrl}/api/NewsLetterSubscription/getAllSubscriptions`,
  structureofcourt: `${apiBaseUrl}/api/StructureContent`,
  organogram: `${apiBaseUrl}/api/CauseOrganogram`,
  judge: `${apiBaseUrl}/api/Judge`,
  currentmaintenance: `${apiBaseUrl}/api/NewsAndUpdates/maintenancealert/current`,
  historymaintenance: `${apiBaseUrl}/api/NewsAndUpdates/maintenancealert/history`,
  noticeRegistration: `${apiBaseUrl}/api/NoticeOfRegistration`,
  legalresource: `${apiBaseUrl}/api/LegalResource`,
  downloadMedialogs: `${apiBaseUrl}/api/DownloadMediaLog`,
  event: `${apiBaseUrl}/api/Event`,
  user: `${apiBaseUrl}/api/AdminUser`,
  role: `${apiBaseUrl}/api/Role`,
  permission: `${apiBaseUrl}/api/Permission`,
};

const alertTypes = {
  success: "success",
  error: "error",
  warning: "warning",
  info: "info",
  question: "question",
} as const;

const languageType = {
  en: 1,
  fr: 2,
  pt: 3,
} as const;

const languageTypeString = ["en", "fr", "pt"] as const;

const TOKEN_KEY = "token";

// Export all variables here.
export const APP_CONSTANTS = {
  apiBaseUrl,
  apiUrls,
  alertTypes,
  languageType,
  languageTypeString,
  TOKEN_KEY,
};
