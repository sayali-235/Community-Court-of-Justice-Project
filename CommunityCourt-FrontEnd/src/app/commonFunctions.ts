// Here we are defning our common functions which is required for our app.
import Swal from "sweetalert2";
import { APP_CONSTANTS } from "./constants";

export function CommanAlert(
  message: string = "Internal server error",
  alertType: keyof typeof APP_CONSTANTS.alertTypes = "error",
) {
  // Swal.fire({
  //   html: `<p style="font-size: 18px;">${message}</p>`,
  //   icon: APP_CONSTANTS.alertTypes[alertType],
  //   confirmButtonText: "Ok",
  //   customClass: {
  //     popup: "small-swal",
  //   },
  // });
  Swal.fire({
    html: `<p style="font-size: 18px;">${message}</p>`,
    icon: APP_CONSTANTS.alertTypes[alertType],
    timer: 3000,
    showConfirmButton: false, // Optional: hides the "Ok" button
    customClass: {
      popup: "small-swal",
    },
  });
}
