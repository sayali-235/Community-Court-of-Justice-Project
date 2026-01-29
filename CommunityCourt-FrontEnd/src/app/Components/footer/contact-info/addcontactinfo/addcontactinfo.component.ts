import { Component } from "@angular/core";
import { Language } from "../../../../Model/language";
import { FooterService } from "../../../../Services/footer/footer.service";
import { LanguageService } from "../../../../Services/language.service";
import { Contactinfo } from "../../../../Model/footer/contactinfo/contactinfo";
import { FormsModule, NgForm } from "@angular/forms";
import { CommonModule } from "@angular/common";

@Component({
  selector: "app-addcontactinfo",
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: "./addcontactinfo.component.html",
  styleUrl: "./addcontactinfo.component.css",
})
export class AddcontactinfoComponent {
  languageList: Language[] = [];
  newContactInfo: Contactinfo = new Contactinfo();
  newinfo?: any[] = [];

  constructor(
    private footerservice: FooterService,
    private languageservice: LanguageService,
  ) {}
  ngOnInit(): void {
    this.languageservice.getLanguages().subscribe(languages => {
      this.languageList = languages;
    });
  }

  addContactInfo(addContactInfoForm: NgForm): void {
    this.footerservice.addFooterContactInfo(this.newContactInfo).subscribe(res => {
      this.newinfo?.push(res);
    });
  }
}
