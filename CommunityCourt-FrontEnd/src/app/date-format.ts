// src/app/date-format.ts
import { MAT_DATE_FORMATS } from "@angular/material/core";

export const CUSTOM_DATE_FORMATS = {
  parse: {
    dateInput: "DD-MM-YYYY",
  },
  display: {
    dateInput: "dd-MM-yyyy",
    monthYearLabel: "MMM YYYY",
    dateA11yLabel: "dd-MM-yyyy",
    monthYearA11yLabel: "MMMM YYYY",
  },
};
