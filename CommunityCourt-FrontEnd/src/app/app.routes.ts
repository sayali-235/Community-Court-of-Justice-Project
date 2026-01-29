import { Routes } from "@angular/router";
import { FileComponent } from "./Components/file/file.component";
import { LoginComponent } from "./Components/auth/login/login.component";
import { DashboardComponent } from "./Components/dashboard/dashboard.component";
import { ForgotPasswordComponent } from "./Components/auth/forgot-password/forgot-password.component";
import { ResetPasswordComponent } from "./Components/auth/reset-password/reset-password.component";
import { AboutusComponent } from "./Components/aboutus/aboutus.component";
import { AddaboutusComponent } from "./Components/addaboutus/addaboutus.component";
import { AboutusdashboardComponent } from "./Components/aboutusdashboard/aboutusdashboard.component";
import { UpdateaboutusComponent } from "./Components/updateaboutus/updateaboutus.component";
import { DeleteaboutuscontentComponent } from "./Components/deleteaboutuscontent/deleteaboutuscontent.component";
import { AppComponent } from "./app.component";
import { HomepageComponent } from "./Components/homepage/homepage.component";
import { ManagefooterdashboardComponent } from "./Components/footer/managefooterdashboard/managefooterdashboard.component";
import { AddcontactinfoComponent } from "./Components/footer/contact-info/addcontactinfo/addcontactinfo.component";
import { PressreleasesComponent } from "./Components/pressreleases/pressreleases.component";
import { MandatepageComponent } from "./Components/aboutussubmenu/mandate/mandatepage/mandatepage.component";
import { PracticalinfodashboardComponent } from "./Components/aboutussubmenu/practicalinfo/practicalinfodashboard/practicalinfodashboard.component";
import { PracticalinfopageComponent } from "./Components/aboutussubmenu/practicalinfo/practicalinfopage/practicalinfopage.component";
import { SearchDocumentComponent } from "./Components/search-document/search-document.component";
import { BasictextdashboardComponent } from "./Components/aboutussubmenu/basictext/basictextdashboard/basictextdashboard.component";
import { BasictextpageComponent } from "./Components/aboutussubmenu/basictext/basictextpage/basictextpage.component";
import { CourtshistorydashboardComponent } from "./Components/aboutussubmenu/courtshistory/courtshistorydashboard/courtshistorydashboard.component";
import { CourtshistorypageComponent } from "./Components/aboutussubmenu/courtshistory/courtshistorypage/courtshistorypage.component";
import { FaqpageComponent } from "./Components/faq/faqpage/faqpage.component";
import { FaqdashboardComponent } from "./Components/faq/faqdashboard/faqdashboard.component";
import { AddfaqComponent } from "./Components/faq/addfaq/addfaq.component";
import { adminRoutes } from "./admin/admin-routes";
import { UpdatefaqComponent } from "./Components/faq/updatefaq/updatefaq.component";
import { EditsubscriptionComponent } from "./Components/newsletter/editsubscription/editsubscription.component";
import { ViewlogsComponent } from "./Components/newsletter/viewlogs/viewlogs.component";
import { EdittemplateComponent } from "./Components/newsletter/edittemplate/edittemplate.component";
import { UpdatetemplateComponent } from "./Components/newsletter/updatetemplate/updatetemplate.component";
import { MissionvisionpageComponent } from "./Components/aboutussubmenu/missionvission/missionvisionpage/missionvisionpage.component";
import { MissionvisiondashboardComponent } from "./Components/aboutussubmenu/missionvission/missionvisiondashboard/missionvisiondashboard.component";
import { MultimediadashboardComponent } from "./Components/multimediadashboard/multimediadashboard.component";
import { BannedashboardComponent } from "./Components/banner/bannedashboard/bannedashboard.component";
import { StructureofcourtpageComponent } from "./Components/Structureofcourt/structureofcourtpage/structureofcourtpage.component";
import { OrganogrampageComponent } from "./Components/Structureofcourt/Organogram/organogrampage/organogrampage.component";
import { JudgepageComponent } from "./Components/Structureofcourt/Judge/judgepage/judgepage.component";
import { authGuard } from "./guards/auth.guard";
import { JudgedetailpageComponent } from "./Components/Structureofcourt/Judge/judgedetailpage/judgedetailpage.component";
import { CauselistpageComponent } from "./Components/CauseList/causelistpage/causelistpage.component";
import { NoticeofregistrationpageComponent } from "./Components/noticeofregistration/noticeofregistrationpage/noticeofregistrationpage.component";
import { PressreleaseComponent } from "./Components/newsandupdates/pressrelease/pressrelease.component";
import { NewsandupdatesbyidComponent } from "./Components/newsandupdates/newsandupdatesbyid/newsandupdatesbyid.component";
import { NewsarticleComponent } from "./Components/newsandupdates/newsarticle/newsarticle.component";
import { AnnouncementComponent } from "./Components/newsandupdates/announcement/announcement.component";
import { MaintenancealertsComponent } from "./Components/newsandupdates/maintenancealerts/maintenancealerts.component";
import { PublicationComponent } from "./Components/publication/publication/publication.component";
import { AnnualreportComponent } from "./Components/publication/annualreport/annualreport.component";
import { BulletinComponent } from "./Components/publication/bulletin/bulletin.component";
import { StructuredetailpageComponent } from "./Components/Structureofcourt/structureofcourtpage/structuredetailpage/structuredetailpage.component";
import { UsersearchcaseComponent } from "./Components/casesanddecisions/user/usersearchcase/usersearchcase.component";
import { UserbrowsecaseComponent } from "./Components/casesanddecisions/user/userbrowsecase/userbrowsecase.component";
import { OtherpublicationsComponent } from "./Components/publication/otherpublications/otherpublications.component";
import { NewsletterComponent } from "./Components/publication/newsletter/newsletter.component";
import { CourtrulesComponent } from "./Components/LegalResource/courtrules/courtrules.component";
import { FulltexttreatiesComponent } from "./Components/LegalResource/Internationaltreaties/fulltexttreaties/fulltexttreaties.component";
import { RactificationstatusComponent } from "./Components/LegalResource/Internationaltreaties/ractificationstatus/ractificationstatus.component";
import { MediapageComponent } from "./Components/media/mediapage/mediapage.component";
import { MediafilepageComponent } from "./Components/media/mediafilepage/mediafilepage.component";
import { PrecedentsdatabaseComponent } from "./Components/LegalResource/LegalPrecedents/precedentsdatabase/precedentsdatabase.component";
import { AddnewsarticlesComponent } from "./Components/newsandupdates/managenewsarticles/addnewsarticles/addnewsarticles.component";
import { VariousdocumentsComponent } from "./Components/publication/variousdocuments/variousdocuments.component";
import { VacanciesComponent } from "./Components/footer/vacancies/vacancies.component";
import { TendersComponent } from "./Components/footer/tenders/tenders.component";
import { VacancyDeatilsComponent } from "./Components/footer/vacancy-deatils/vacancy-deatils.component";
import { TenderDetailsComponent } from "./Components/footer/tender-details/tender-details.component";
import { DecisionofcourtpageComponent } from "./Components/CasesandDecision/decisionofcourtpage/decisionofcourtpage.component";
import { ArchievedproceedingsComponent } from "./Components/eventsofcourt/internationalconferences/archievedproceedings.component";
import { ExternalcourtsessionsComponent } from "./Components/eventsofcourt/externalcourtsessions/externalcourtsessions.component";
import { UpcominghearingsComponent } from "./Components/eventsofcourt/upcominghearings/upcominghearings.component";
import { OthereventsComponent } from "./Components/eventsofcourt/otherevents/otherevents.component";
import { CaseDetailsComponent } from "./Components/case-details/case-details.component";
export const routes: Routes = [
  ...adminRoutes,
  { path: "file", component: FileComponent },
  { path: "login", component: LoginComponent, canActivate: [authGuard] },
  { path: "forgot-password", component: ForgotPasswordComponent },
  { path: "reset-password", component: ResetPasswordComponent },
  { path: "about-us", component: AboutusComponent },
  { path: "delete-aboutus", component: DeleteaboutuscontentComponent },
  { path: "", pathMatch: "full", component: HomepageComponent },
  { path: "footerdashboard", component: ManagefooterdashboardComponent },
  { path: "addcontactinfo", component: AddcontactinfoComponent },
  { path: "press-release", component: PressreleasesComponent },
  { path: "mandatepage", component: MandatepageComponent },
  { path: "practicalinfopage", component: PracticalinfopageComponent },
  { path: "basictextpage", component: BasictextpageComponent },
  { path: "courtshistorypage", component: CourtshistorypageComponent },
  { path: "search-document", component: SearchDocumentComponent },
  { path: "faqs", component: FaqpageComponent },
  { path: "updatefaq", component: UpdatefaqComponent },
  { path: "mission-visionpage", component: MissionvisionpageComponent },
  { path: "mvdashboard", component: MissionvisiondashboardComponent },
  { path: "bannerdashboard", component: BannedashboardComponent },
  { path: "multimediadashboard", component: MultimediadashboardComponent },

  { path: "structureofcourt", component: StructureofcourtpageComponent },
  { path: "structureofcourtdetailpage/:id", component: StructuredetailpageComponent },

  { path: "organogram", component: OrganogrampageComponent },
  { path: "judge/:type", component: JudgepageComponent },
  { path: "pressrelease", component: PressreleaseComponent },
  { path: "newsandupdatesbyid/:id", component: NewsandupdatesbyidComponent },
  { path: "newsarticle", component: NewsarticleComponent },
  { path: "announcement", component: AnnouncementComponent },

  { path: "judge/judgedetailpage/:id", component: JudgedetailpageComponent },

  //causelist
  { path: "causelist", component: CauselistpageComponent },
  //maintenance alerts
  { path: "maintenancealerts", component: MaintenancealertsComponent },

  //publication
  { path: "various_documents", component: VariousdocumentsComponent },
  { path: "law_report", component: PublicationComponent },
  { path: "annual_report", component: AnnualreportComponent },
  { path: "bulletin", component: BulletinComponent },
  { path: "other_publications", component: OtherpublicationsComponent },
  { path: "newsletter", component: NewsletterComponent },

  //Notice Of Registration
  { path: "noticeofregistrationpage", component: NoticeofregistrationpageComponent },

  { path: "usersearchcase", component: UsersearchcaseComponent },
  { path: "userbrowsecase", component: UserbrowsecaseComponent },
  //LegalResources
  { path: "legalresources/courtrule", component: CourtrulesComponent },
  {
    path: "legalresource/internationaltreaties/full-texttreaties",
    component: FulltexttreatiesComponent,
  },
  {
    path: "legalresource/internationaltreaties/ractificationstatus",
    component: RactificationstatusComponent,
  },
  {
    path: "legalresource/legalprecedents/precedentdatabase",
    component: PrecedentsdatabaseComponent,
  },
  //Media
  { path: "media", component: MediapageComponent },
  { path: "media-files/:title", component: MediafilepageComponent },

  {
    path: "vacancies",
    component: VacanciesComponent,
  },
  { path: "vacancies/:id", component: VacancyDeatilsComponent },
  {
    path: "tenders",
    component: TendersComponent,
  },
  { path: "tenders/:id", component: TenderDetailsComponent },

  //decision of court
  { path: "decisionofcourt", component: DecisionofcourtpageComponent },

  //Events of court
  { path: "proceedings", component: ArchievedproceedingsComponent },

  { path: "externalcourtsessions", component: ExternalcourtsessionsComponent },
  { path: "upcominghearings", component: UpcominghearingsComponent },
  { path: "otherevents", component: OthereventsComponent },

  { path: "case-details", component: CaseDetailsComponent },
];
