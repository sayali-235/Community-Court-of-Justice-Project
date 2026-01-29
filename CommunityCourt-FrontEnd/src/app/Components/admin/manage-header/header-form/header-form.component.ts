import { Component, OnInit } from "@angular/core";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { ActivatedRoute, Router } from "@angular/router";
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from "@angular/forms";
import { CommonModule } from "@angular/common";
import { HeaderService } from "../../../../Services/header/header.service";
import { CommanAlert } from "../../../../commonFunctions";
import { APP_CONSTANTS } from "../../../../constants";

@Component({
  selector: "app-header-form",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, BackButtonComponent],
  templateUrl: "./header-form.component.html",
  styleUrl: "./header-form.component.css",
})
export class HeaderFormComponent implements OnInit {
  headerForm!: FormGroup;
  isEdit: boolean = false;
  logoPreview: string | ArrayBuffer | null = null;
  formSubmitted: boolean = false;
  headerData: {
    courtInfoId: number;
    logoPath: string;
    languageId: number;
    courtInfo: string;
    language: string;
  }[] = [
    {
      courtInfoId: 0,
      logoPath: "",
      languageId: 0,
      courtInfo: "",
      language: "",
    },
  ];

  headerEditData: {
    courtInfoId: number;
    logoPath: string;
    languageId: number;
    courtInfo: string;
    language: string;
  } = {
    courtInfoId: 0,
    logoPath: "",
    languageId: 0,
    courtInfo: "",
    language: "",
  };
  headerId: string = "";
  languages = ["English", "French", "Portuguese"];

  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private headerService: HeaderService,
  ) {
    this.router.events.subscribe(() => {
      this.isEdit = this.router.url.includes("edit") ? true : false;
      this.headerForm = this.fb.group({
        courtInfo: ["", [Validators.required, this.titleValidator]],
        logo: [null, this.isEdit ? [] : Validators.required],
        language: ["", Validators.required],
      });
    });
  }

  ngOnInit(): void {
    if (this.isEdit) {
      this.headerId = this.route.snapshot.queryParamMap.get("courtInfoId") || "";
      this.getHeaderById(this.headerId);
    }
    this.getHeaders();
  }

  getHeaders() {
    this.headerService.getHeader().subscribe({
      next: response => {
        console.log({ response });
        this.headerData = response;
        this.headerData.map((header, index) => {
          this.headerData[index].language = this.languages[header.languageId - 1];
        });
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  getHeaderById(id: string) {
    this.headerService.getHeaderById(id).subscribe({
      next: response => {
        console.log({ headerEditData: response });
        this.headerEditData = response;
        this.headerForm.patchValue({
          courtInfoId: this.headerEditData.courtInfoId,
          logoPath: this.headerEditData.logoPath,
          languageId: this.headerEditData.languageId,
          courtInfo: this.headerEditData.courtInfo,
          language: this.languages[this.headerEditData.languageId - 1] || "English",
          logo: null,
        });

        this.logoPreview = APP_CONSTANTS.apiBaseUrl + "/" + this.headerEditData.logoPath;
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
  }

  onLogoChange(event: Event) {
    // const file = (event.target as HTMLInputElement)?.files?.[0];
    // if (file) {
    //   this.headerForm.patchValue({ logo: file });
    //   this.headerForm.get("logo")?.updateValueAndValidity();

    //   const reader = new FileReader();
    //   reader.onload = () => {
    //     this.logoPreview = reader.result;
    //   };
    //   reader.readAsDataURL(file);
    // }

    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      const validTypes = ["image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp"];

      if (!validTypes.includes(file.type)) {
        this.headerForm.get("logo")?.setErrors({ invalidFileType: true });
        this.logoPreview = null;
        return;
      }

      this.headerForm.patchValue({ logo: file });
      this.headerForm.get("logo")?.updateValueAndValidity();

      const reader = new FileReader();
      reader.onload = () => {
        this.logoPreview = reader.result as string;
      };
      reader.readAsDataURL(file);
    }
  }

  titleValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (!value) return null;

    const startsWithSpace = /^\s/.test(value);
    const startsWithNumber = /^[0-9]/.test(value);

    if (startsWithSpace || startsWithNumber) {
      return { invalidTitle: true };
    }
    return null;
  }

  onSubmit() {
    this.formSubmitted = true;
    if (this.headerForm.valid) {
      let languageIdIndex = this.languages.indexOf(this.headerForm.value.language) + 1;
      const formData = new FormData();
      formData.append("CourtInfo", this.headerForm.value.courtInfo);
      if (this.headerForm.value.logo) {
        formData.append("Logo", this.headerForm.value.logo);
      }
      // if (this.isEdit && !this.headerForm.value.logo) {
      //   formData.append("LogoPath", this.headerForm.value.logoPath);
      // }

      console.log({ isedit: this.isEdit });
      if (this.isEdit) {
        formData.append(
          "LogoPath",
          this.headerForm.value.logoPath || this.headerEditData.logoPath || "",
        );
      }
      formData.append("LanguageId", `${languageIdIndex}`);

      console.log("Form submitted!", this.headerForm.value);
      // Send formData to your API here

      formData.forEach((key, data) => {
        console.log({ key });
        console.log({ data });
      });
      if (this.isEdit) {
        this.headerService.updateHeader(this.headerId, formData).subscribe({
          next: response => {
            console.log({ update_header_response: response });
            CommanAlert("Header updated successfully.", APP_CONSTANTS.alertTypes.success);
            this.router.navigate(["/admin/manage-header/list"]);
          },
          error: error => {
            CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
            console.error(error);
          },
        });
      } else {
        if (this.headerData.length >= 3) {
          CommanAlert(
            "Header with this language is already exists!",
            APP_CONSTANTS.alertTypes.error,
          );
        } else {
          this.headerService.addHeader(formData).subscribe({
            next: response => {
              console.log({ add_header_response: response });
              CommanAlert("Header added successfully.", APP_CONSTANTS.alertTypes.success);
              this.router.navigate(["/admin/manage-header/list"]);
            },
            error: error => {
              CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
              console.error(error);
            },
          });
        }
      }
    }
  }
}
