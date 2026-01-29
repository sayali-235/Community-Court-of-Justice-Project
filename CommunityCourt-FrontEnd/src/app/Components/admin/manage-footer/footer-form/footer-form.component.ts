import { Component, inject } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { FooterService } from "../../../../Services/footer/footer.service";
import { LanguageService } from "../../../../Services/language.service";
import { Contactinfo } from "../../../../Model/footer/contactinfo/contactinfo";
import { Legal } from "../../../../Model/footer/legal/legal";
import { QuickLink } from "../../../../Model/footer/quick-link/quick-info";
import { CommanAlert } from "../../../../commonFunctions";
import { APP_CONSTANTS } from "../../../../constants";
import { CommonModule } from "@angular/common";
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from "@angular/forms";
import { BackButtonComponent } from "../../../../shared/back-button/back-button.component";
import { Vacancies } from "../../../../Model/footer/vacancies/vacancies";
import { TextEditorComponent } from "../../../../shared/text-editor/text-editor.component";
import { Tender } from "../../../../Model/footer/Tender/tender";
import { DomSanitizer, SafeResourceUrl } from "@angular/platform-browser";

@Component({
  selector: "app-footer-form",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, BackButtonComponent, TextEditorComponent],
  templateUrl: "./footer-form.component.html",
  styleUrl: "./footer-form.component.css",
})
export class FooterFormComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly footerService = inject(FooterService);
  private readonly languageService = inject(LanguageService);
  private readonly fb = inject(FormBuilder);

  footerTypeList = [
    "contact-information",
    "opportunities",
    "vacancies",
    "invitations-to-tenders",
    "quick-links",
    "legal",
  ];
  footerType: string = "";
  languages: any[] = [];
  footerData: Contactinfo[] | Legal[] | QuickLink[] | Vacancies[] | Tender[] = [];
  queryParamId: string = "";
  isEdit: boolean = false;
  formSubmitted: boolean = false;
  footerId: string = "";
  idKey = "";

  logoPreview: string | ArrayBuffer | null = null;
  previewFileUrl: any = null;

  footerForm!: FormGroup;

  constructor(private sanitizer: DomSanitizer) {
    this.router.events.subscribe(() => {
      this.isEdit = this.router.url.includes("edit") ? true : false;

      this.footerForm = this.fb.group({
        title: ["", [Validators.required, this.titleValidator]],
        language: ["", Validators.required],
        address: [""],
        email: ["", this.emailValidator],
        languageId: [1],
        websiteLink: ["", this.urlValidator],
        url: ["", this.urlValidator],
        content: [""],
        details: [""],
        image: [null],
        imageUrl: [""],
        pdf: [null],
        pdfLink: [""],
      });
    });
  }

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(qParams => {
      this.queryParamId = qParams.get("id") || "";
    });
    this.route.paramMap.subscribe(params => {
      const footerTypeParam = params.get("type") || "";
      console.log({ footerTypeParam });
      if (!this.footerTypeList.includes(footerTypeParam)) {
        this.router.navigate(["/"]);
        return;
      }
      this.footerType = footerTypeParam;

      // Required parameter
      // if (this.footerType === "contact-information" && this.footerForm) {
      //   const websiteLinkControl = this.footerForm.get("websiteLink");
      //   websiteLinkControl?.addValidators(Validators.required);
      //   websiteLinkControl?.updateValueAndValidity();
      // } else if (
      //   (this.footerType === "quick-links" || this.footerType === "legal") &&
      //   this.footerForm
      // ) {
      //   const urlControl = this.footerForm.get("url");
      //   urlControl?.addValidators(Validators.required);
      //   urlControl?.updateValueAndValidity();
      // }

      let apiType = "";
      if (this.footerType === "contact-information") {
        apiType = "GetAllContactInfo";
      }
      if (this.footerType === "vacancies") {
        apiType = "GetAllVacancy";
      }
      if (this.footerType === "invitations-to-tenders") {
        apiType = "GetAllTenders";
      }
      if (this.footerType === "quick-links") {
        apiType = "getAllQuickLinks";
      }
      if (this.footerType === "legal") {
        apiType = "GetAllLegal";
      }

      if (apiType !== "") {
        this.footerService.getAdminFooterList(apiType).subscribe({
          next: data => {
            console.log({ data });
            this.footerData = data;
            this.languageService.getLanguages().subscribe({
              next: languages => {
                this.languages = languages;
                // this.languages.map(lang => {
                //   this.footerData.map(footerDataItem => {
                //     if (footerDataItem.languageId === lang.id) {
                //       footerDataItem.language = lang;
                //     }
                //   });
                // });
              },
              error: error => {
                CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
                console.error(error);
              },
            });
          },
          error: error => {
            CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
            console.error(error);
          },
        });
      }

      if (this.isEdit) {
        if (this.footerType === "contact-information") {
          this.idKey = "contactInfoId";
        } else if (this.footerType === "vacancies") {
          this.idKey = "vacancyId";
        } else if (this.footerType === "invitations-to-tenders") {
          this.idKey = "tenderId";
        } else if (this.footerType === "quick-links") {
          this.idKey = "quickLinkId";
        } else if (this.footerType === "legal") {
          this.idKey = "legalId";
        }
        this.footerId = this.route.snapshot.queryParamMap.get(this.idKey) || "";
        this.getFooterDataById();
      }
    });
  }

  onLogoChange(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      const validTypes = ["image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp"];

      if (!validTypes.includes(file.type)) {
        this.footerForm.get("image")?.setErrors({ invalidFileType: true });
        this.logoPreview = null;
        return;
      }

      this.footerForm.patchValue({ image: file });
      this.footerForm.get("image")?.updateValueAndValidity();

      const reader = new FileReader();
      reader.onload = () => {
        this.logoPreview = reader.result as string;
      };
      reader.readAsDataURL(file);
    }
  }

  updateContentFromEditor(html: string): void {
    if (this.footerForm) {
      this.footerForm.value.content = html;
    }
  }

  getFooterDataById() {
    this.footerService.getFooterDataById(this.footerType, this.footerId).subscribe({
      next: response => {
        console.log({ "get footer data response": response });
        this.footerData = response;
        // this.footerData.map((footer, index) => {
        //   this.footerData[index].language = this.languages[footer.languageId - 1];
        // });

        this.footerForm.patchValue({
          ...response,
          language: response.languageId,
        });
        if (response.imageUrl !== null && response.imageUrl !== "") {
          this.footerForm.patchValue({ imageUrl: response.imageUrl });
          this.footerForm.get("imageUrl")?.updateValueAndValidity();
          this.logoPreview = APP_CONSTANTS.apiBaseUrl + "/" + response.imageUrl;
        }
        if (response.pdfLink !== null && response.pdfLink !== "") {
          // this.previewFileUrl = APP_CONSTANTS.apiBaseUrl + "/" + response.pdfLink;
          this.footerForm.patchValue({ pdfLink: response.pdfLink });
          this.footerForm.get("pdfLink")?.updateValueAndValidity();
          this.previewFileUrl = this.sanitizer.bypassSecurityTrustResourceUrl(
            APP_CONSTANTS.apiBaseUrl + "/" + response.pdfLink,
          );
        }
      },
      error: error => {
        CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
        console.error(error);
      },
    });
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

  emailValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (!value) return null;

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/i;
    return emailRegex.test(value) ? null : { invalidEmail: true };
  }

  urlValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (!value) return null; // Allow empty string

    const urlRegex = /^(https?:\/\/)?([\w-]+\.)+[\w-]{2,}(\/[\w-./?%&=]*)?$/i;
    return urlRegex.test(value) ? null : { invalidUrl: true };
  }

  onSubmit() {
    this.formSubmitted = true;
    // console.log({ "this.footerForm": this.footerForm });
    // console.log({ "this.footerForm.valid": this.footerForm.valid });

    if (this.footerForm.valid) {
      let languageIdIndex = this.footerForm.value.language;
      if (typeof this.footerForm.value.language === "string") {
        this.footerForm.value.languageId = parseInt(this.footerForm.value.language);
      }
      console.log({ footerId: this.footerId });
      console.log({ "this.idKey": this.idKey });
      if (this.footerId) {
        this.footerForm.value[this.idKey] = this.footerId;
      }

      const formData = new FormData();
      formData.append(this.idKey, this.footerId);
      formData.append("title", this.footerForm.value.title);
      formData.append("LanguageId", `${languageIdIndex}`);

      if (this.footerType === "contact-information") {
        formData.append("websiteLink", this.footerForm.value.websiteLink);
      } else if (this.footerType === "quick-links" || this.footerType === "legal") {
        formData.append("url", this.footerForm.value.url);
      }

      console.log({ "this.footerForm.value": this.footerForm.value });
      // Send formData to your API here

      formData.forEach((key, data) => {
        console.log({ key });
        console.log({ data });
      });

      if (this.isEdit) {
        console.log("edit form");
        if (this.footerType === "vacancies" || this.footerType === "invitations-to-tenders") {
          if (this.footerForm.value.details) {
            formData.append("details", this.footerForm.value.details);
          }
          if (this.footerForm.value.content) {
            formData.append("content", this.footerForm.value.content);
          }
          console.log({ "this.footerForm.value.image": this.footerForm.value.image });
          if (this.footerForm.value.image) {
            formData.append("image", this.footerForm.value.image);
          }
          if (this.footerForm.value.imageUrl) {
            formData.append("imageUrl", this.footerForm.value.imageUrl);
          }
          if (this.footerForm.value.issueDate) {
            formData.append("issueDate", this.footerForm.value.issueDate);
          }
          if (this.footerForm.value.submissionDate) {
            formData.append("submissionDate", this.footerForm.value.submissionDate);
          }
          console.log({ "this.footerForm.value.pdf": this.footerForm.value.pdf });
          if (this.footerForm.value.pdfLink) {
            formData.append("pdfLink", this.footerForm.value.pdfLink);
          }
          if (this.footerForm.value.pdf) {
            formData.append("pdf", this.footerForm.value.pdf);
          }

          // this.footerService.updateFooterData(formData, this.footerType, this.footerId).subscribe({
          let content;
          content = formData;
          // if (this.footerForm.value.image) {
          //   content = formData;
          // } else {
          //   content = this.footerForm.value;
          // }
          this.footerService.updateFooterData(content, this.footerType, this.footerId).subscribe({
            next: response => {
              console.log({ add_footer_response: response });
              CommanAlert(
                `${this.footerType.replaceAll("-", " ")} updated successfully.`,
                APP_CONSTANTS.alertTypes.success,
              );
              // this.router.navigate([`/admin/manage-footer/list/`${this.footerType}`]);
            },
            error: error => {
              CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
              console.error(error);
            },
          });
        } else {
          if (this.footerForm.value.details) {
            formData.append("details", this.footerForm.value.details);
          }
          if (this.footerForm.value.content) {
            formData.append("content", this.footerForm.value.content);
          }
          if (this.footerForm.value.image) {
            formData.append("image", this.footerForm.value.image);
          }

          if (this.footerForm.value.issueDate) {
            formData.append("issueDate", this.footerForm.value.issueDate);
          }
          if (this.footerForm.value.submissionDate) {
            formData.append("submissionDate", this.footerForm.value.submissionDate);
          }
          if (this.footerForm.value.pdf) {
            formData.append("pdf", this.footerForm.value.pdf);
          }

          this.footerService.updateFooterData(formData, this.footerType, this.footerId).subscribe({
            next: response => {
              console.log({ add_footer_response: response });
              CommanAlert(
                `${this.footerType.replaceAll("-", " ")} updated successfully.`,
                APP_CONSTANTS.alertTypes.success,
              );
              // this.router.navigate([`/admin/manage-footer/list/`${this.footerType}`]);
            },
            error: error => {
              CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
              console.error(error);
            },
          });
        }
      } else {
        if (this.footerType === "vacancies" || this.footerType === "invitations-to-tenders") {
          console.log({ "this.footerForm.value": this.footerForm.value });
          if (this.footerForm.value.details) {
            formData.append("details", this.footerForm.value.details);
          }
          if (this.footerForm.value.content) {
            formData.append("content", this.footerForm.value.content);
          }
          if (this.footerForm.value.image) {
            formData.append("image", this.footerForm.value.image);
          }
          if (this.footerForm.value.pdf) {
            formData.append("pdf", this.footerForm.value.pdf);
          }
          console.log("form data");
          formData.forEach((key, data) => {
            console.log({ key });
            console.log({ data });
          });

          // if (this.footerForm.value.issueDate) {
          //   formData.append("issueDate", this.footerForm.value.issueDate);
          // }
          // if (this.footerForm.value.submissionDate) {
          //   formData.append("submissionDate", this.footerForm.value.submissionDate);
          // }
          // if (this.footerForm.value.pdf) {
          //   formData.append("pdf", this.footerForm.value.pdf);
          // }

          // this.footerService.updateFooterData(formData, this.footerType, this.footerId).subscribe({
          let content;
          if (this.footerForm.value.image || this.footerForm.value.pdf) {
            content = formData;
          } else {
            content = this.footerForm.value;
          }
          this.footerService.addFooterData(formData, this.footerType).subscribe({
            next: response => {
              console.log({ add_footer_response: response });
              CommanAlert(
                `${this.footerType.replaceAll("-", " ")} added successfully.`,
                APP_CONSTANTS.alertTypes.success,
              );
              this.router.navigate([`/admin/manage-footer/list/${this.footerType}`]);
            },
            error: error => {
              CommanAlert(error.error.message, APP_CONSTANTS.alertTypes.error);
              console.error(error);
            },
          });
        } else {
          this.footerService.addFooterData(this.footerForm.value, this.footerType).subscribe({
            next: response => {
              console.log({ add_footer_response: response });
              CommanAlert(
                `${this.footerType.replaceAll("-", " ")} added successfully.`,
                APP_CONSTANTS.alertTypes.success,
              );
              this.router.navigate([`/admin/manage-footer/list/${this.footerType}`]);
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

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];

      const validTypes = ["application/pdf"];

      if (!validTypes.includes(file.type)) {
        this.footerForm.get("pdf")?.setErrors({ invalidFileType: true });
        this.previewFileUrl = null;
        return;
      }

      this.footerForm.patchValue({ pdf: file });
      this.footerForm.get("pdf")?.updateValueAndValidity();

      // const reader = new FileReader();
      // reader.onload = () => {
      //   this.previewFileUrl = reader.result as string;
      // };
      // reader.readAsDataURL(file);

      // reader.onload = e => (this.previewFileUrl = e.target?.result || null);
      // reader.readAsDataURL(file);

      const reader = new FileReader();
      reader.onload = () => {
        const base64Url = reader.result as string;
        this.previewFileUrl = this.sanitizer.bypassSecurityTrustResourceUrl(base64Url);
      };
      reader.readAsDataURL(file);
    }
  }

  getSanitizedFileUrl(filePath?: string): SafeResourceUrl | null {
    const fullUrl = filePath ? `${APP_CONSTANTS.apiBaseUrl}/${filePath}` : "";
    return fullUrl ? this.sanitizer.bypassSecurityTrustResourceUrl(fullUrl) : null;
  }
}
