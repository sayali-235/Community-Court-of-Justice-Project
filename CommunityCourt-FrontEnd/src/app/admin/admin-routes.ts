import { HeaderListComponent } from "./../Components/admin/manage-header/header-list/header-list.component";
import { Routes } from "@angular/router";
import { authGuard } from "../guards/auth.guard";
import { HeaderFormComponent } from "../Components/admin/manage-header/header-form/header-form.component";
import { AddfaqComponent } from "../Components/faq/addfaq/addfaq.component";
import { UpdatefaqComponent } from "../Components/faq/updatefaq/updatefaq.component";
import { FaqdashboardComponent } from "../Components/faq/faqdashboard/faqdashboard.component";
import { MissionvisiondashboardComponent } from "../Components/aboutussubmenu/missionvission/missionvisiondashboard/missionvisiondashboard.component";
import { AddaboutusComponent } from "../Components/addaboutus/addaboutus.component";
import { UpdateaboutusComponent } from "../Components/updateaboutus/updateaboutus.component";
import { PracticalinfodashboardComponent } from "../Components/aboutussubmenu/practicalinfo/practicalinfodashboard/practicalinfodashboard.component";
import { BasictextdashboardComponent } from "../Components/aboutussubmenu/basictext/basictextdashboard/basictextdashboard.component";
import { CourtshistorydashboardComponent } from "../Components/aboutussubmenu/courtshistory/courtshistorydashboard/courtshistorydashboard.component";
import { AboutusdashboardComponent } from "../Components/aboutusdashboard/aboutusdashboard.component";
import { MultimediadashboardComponent } from "../Components/multimediadashboard/multimediadashboard.component";
import { AddmultimediaComponent } from "../Components/addmultimedia/addmultimedia.component";
import { BannedashboardComponent } from "../Components/banner/bannedashboard/bannedashboard.component";
import { AddbannerComponent } from "../Components/banner/addbanner/addbanner.component";
import { UpdatebannerComponent } from "../Components/banner/updatebanner/updatebanner.component";
import { EditsubscriptionComponent } from "../Components/newsletter/editsubscription/editsubscription.component";
import { ViewlogsComponent } from "../Components/newsletter/viewlogs/viewlogs.component";
import { EdittemplateComponent } from "../Components/newsletter/edittemplate/edittemplate.component";
import { UpdatetemplateComponent } from "../Components/newsletter/updatetemplate/updatetemplate.component";
import { ViewmessagesComponent } from "../Components/messagecenter/viewmessages/viewmessages.component";
import { UpdatemultimediaComponent } from "../Components/updatemultimedia/updatemultimedia.component";
import { SendreplyComponent } from "../Components/messagecenter/sendreply/sendreply.component";
import { ViewrepliesComponent } from "../Components/messagecenter/viewreplies/viewreplies.component";
import { SeerepliesComponent } from "../Components/messagecenter/seereplies/seereplies.component";
import { StructureofcourtdashboardComponent } from "../Components/Structureofcourt/structureofcourtdashboard/structureofcourtdashboard.component";
import { AddstructurecourtpageComponent } from "../Components/Structureofcourt/structureofcourtpage/addstructurecourtpage/addstructurecourtpage.component";
import { UpdatestructurecourtpageComponent } from "../Components/Structureofcourt/structureofcourtpage/updatestructurecourtpage/updatestructurecourtpage.component";
import { OrganogramdashboardComponent } from "../Components/Structureofcourt/Organogram/organogramdashboard/organogramdashboard.component";
import { AddorganogramComponent } from "../Components/Structureofcourt/Organogram/addorganogram/addorganogram.component";
import { UpdateorganogramComponent } from "../Components/Structureofcourt/Organogram/updateorganogram/updateorganogram.component";
import { JudgedashboardComponent } from "../Components/Structureofcourt/Judge/judgedashboard/judgedashboard.component";
import { AddjudgeComponent } from "../Components/Structureofcourt/Judge/addjudge/addjudge.component";
import { ManagefooterdashboardComponent } from "../Components/footer/managefooterdashboard/managefooterdashboard.component";
import { MenudashboardComponent } from "../Components/menu/menudashboard/menudashboard.component";
import { AddmenuComponent } from "../Components/menu/addmenu/addmenu.component";
import { UpdatemenuComponent } from "../Components/menu/updatemenu/updatemenu.component";

import { SearchcasesComponent } from "../Components/casesanddecisions/searchcases/searchcases.component";
import { EditCasesComponent } from "../Components/casesanddecisions/editcases/editcases.component";
import { CreatenewcasesComponent } from "../Components/casesanddecisions/createnewcases/createnewcases.component";
import { UpdatejudgeComponent } from "../Components/Structureofcourt/Judge/updatejudge/updatejudge.component";
import { CauselistdashboardComponent } from "../Components/CauseList/causelistdashboard/causelistdashboard.component";
import { AddcauselistComponent } from "../Components/CauseList/addcauselist/addcauselist.component";
import { UpdatecauselistComponent } from "../Components/CauseList/updatecauselist/updatecauselist.component";
import { FooterFormComponent } from "../Components/admin/manage-footer/footer-form/footer-form.component";
import { FooterTableComponent } from "../Components/admin/manage-footer/footer-table/footer-table.component";
import { NoticeofregistrationdashboardComponent } from "../Components/noticeofregistration/noticeofregistrationdashboard/noticeofregistrationdashboard.component";
import { AddnoticeofregistrationComponent } from "../Components/noticeofregistration/addnoticeofregistration/addnoticeofregistration.component";
import { ManagepressreleaseComponent } from "../Components/newsandupdates/managepressrelease/managepressrelease.component";
import { EditpressreleaseComponent } from "../Components/newsandupdates/managepressrelease/editpressrelease/editpressrelease.component";
import { AddpressreleaseComponent } from "../Components/newsandupdates/managepressrelease/addpressrelease/addpressrelease.component";
import { PublicationdashboardComponent } from "../Components/publication/publicationdashboard/publicationdashboard.component";
import { AddpublicationdashboardComponent } from "../Components/publication/addpublicationdashboard/addpublicationdashboard.component";
import { ViewbrowsecasesComponent } from "../Components/casesanddecisions/browsecases/viewbrowsecases/viewbrowsecases.component";
import { EditbrowsecasesComponent } from "../Components/casesanddecisions/browsecases/editbrowsecases/editbrowsecases.component";
import { FulltexttreatiesdashboardComponent } from "../Components/LegalResource/Internationaltreaties/fulltexttreaties/fulltexttreatiesdashboard/fulltexttreatiesdashboard.component";
import { AddfulltexttreatiesComponent } from "../Components/LegalResource/Internationaltreaties/fulltexttreaties/addfulltexttreaties/addfulltexttreaties.component";
import { UpdatefulltexttreatiesComponent } from "../Components/LegalResource/Internationaltreaties/fulltexttreaties/updatefulltexttreaties/updatefulltexttreaties.component";
import { RactificationstatusdashboardComponent } from "../Components/LegalResource/Internationaltreaties/ractificationstatus/ractificationstatusdashboard/ractificationstatusdashboard.component";
import { AddractificationstatusComponent } from "../Components/LegalResource/Internationaltreaties/ractificationstatus/addractificationstatus/addractificationstatus.component";
import { UpdateractificationstatusComponent } from "../Components/LegalResource/Internationaltreaties/ractificationstatus/updateractificationstatus/updateractificationstatus.component";
import { CourtrulesdashboardComponent } from "../Components/LegalResource/courtrules/courtrulesdashboard/courtrulesdashboard.component";
import { ViewnewsarticlesComponent } from "../Components/newsandupdates/managenewsarticles/viewnewsarticles/viewnewsarticles.component";
import { AddnewsarticlesComponent } from "../Components/newsandupdates/managenewsarticles/addnewsarticles/addnewsarticles.component";
import { EditnewsarticleComponent } from "../Components/newsandupdates/managenewsarticles/editnewsarticle/editnewsarticle.component";
import { ViewannouncementComponent } from "../Components/newsandupdates/manageannouncement/viewannouncement/viewannouncement.component";
import { EditannouncementComponent } from "../Components/newsandupdates/manageannouncement/editannouncement/editannouncement.component";
import { AddannouncementComponent } from "../Components/newsandupdates/manageannouncement/addannouncement/addannouncement.component";
import { ViewmaintenancealertComponent } from "../Components/newsandupdates/managemaintenancealerts/viewmaintenancealert/viewmaintenancealert.component";
import { EditmaintenancealertComponent } from "../Components/newsandupdates/managemaintenancealerts/editmaintenancealert/editmaintenancealert.component";
import { AddmaintenancealertComponent } from "../Components/newsandupdates/managemaintenancealerts/addmaintenancealert/addmaintenancealert.component";
import { AddcourtrulesComponent } from "../Components/LegalResource/courtrules/addcourtrules/addcourtrules.component";
import { UpdatecourtrulesComponent } from "../Components/LegalResource/courtrules/updatecourtrules/updatecourtrules.component";
import { ViewcaseComponent } from "../Components/casesanddecisions/viewcase/viewcase.component";
import { ViewlogsdataComponent } from "../Components/newsletter/viewlogsdata/viewlogsdata.component";
import { AddbrowsecaseComponent } from "../Components/casesanddecisions/browsecases/addbrowsecase/addbrowsecase.component";
import { ViewexternalcourtsessionsComponent } from "../Components/eventsofcourt/externalcourtsessions/manageexternalcourtsessions/viewexternalcourtsessions/viewexternalcourtsessions.component";
import { AddexternalcourtsessionsComponent } from "../Components/eventsofcourt/externalcourtsessions/manageexternalcourtsessions/addexternalcourtsessions/addexternalcourtsessions.component";
import { EditexternalcourtsessionsComponent } from "../Components/eventsofcourt/externalcourtsessions/manageexternalcourtsessions/editexternalcourtsessions/editexternalcourtsessions.component";
import { UpcominghearingdashboardComponent } from "../Components/eventsofcourt/upcominghearings/upcominghearingdashboard/upcominghearingdashboard.component";
// import { AddupdateupcominghearingComponent } from "../Components/eventsofcourt/upcominghearings/addupcominghearing/addupcominghearing.component";
import { AddhearingComponent } from "../Components/eventsofcourt/upcominghearings/addhearing/addhearing.component";
import { UpdateupcominghearingComponent } from "../Components/eventsofcourt/upcominghearings/updateupcominghearing/updateupcominghearing.component";
import { internationcondashboardComponent } from "../Components/eventsofcourt/internationalconferences/manageinternationalcon/internationcondashboard/internationcondashboard/internationcondashboard.component";
import { addinternationalconComponent } from "../Components/eventsofcourt/internationalconferences/manageinternationalcon/addinternationalcon/addinternationalcon/addinternationalcon.component";
import { updateinternationalconComponent } from "../Components/eventsofcourt/internationalconferences/manageinternationalcon/updateinternationalcon/updateinternationalcon/updateinternationalcon.component";
import { AdduserComponent } from "../Components/user/adduser/adduser.component";
import { GetalluserComponent } from "../Components/user/getalluser/getalluser.component";
import { ManagerolepermissionComponent } from "../Components/user/managerolepermission/managerolepermission.component";
import { EditmanagerolepermissionComponent } from "../Components/user/editmanagerolepermission/editmanagerolepermission.component";
// import { AddeventsofcourtComponent } from "../Components/eventsofcourt/addeventsofcourt/addeventsofcourt.component";
export const adminRoutes: Routes = [
  {
    path: "admin",
    canActivate: [authGuard],
    children: [
      // Add here admin routes

      // Header Routes
      { path: "manage-header/add", component: HeaderFormComponent },
      { path: "manage-header/edit", component: HeaderFormComponent },
      { path: "manage-header/list", component: HeaderListComponent },

      // Footer Routes
      { path: "manage-footer/add/:type", component: FooterFormComponent },
      { path: "manage-footer/edit/:type", component: FooterFormComponent },
      { path: "manage-footer/list/:type", component: FooterTableComponent },

      //FAQs admin route
      { path: "manage-FAQ/add", component: AddfaqComponent },
      { path: "manage-FAQ/update", component: UpdatefaqComponent },
      { path: "manage-FAQ/faqsdashboard", component: FaqdashboardComponent },

      //Aboutus

      { path: "manage-aboutus/add-aboutus", component: AddaboutusComponent },
      { path: "manage-aboutus/update-aboutus", component: UpdateaboutusComponent },
      { path: "manage-aboutus/practicalinfodashboard", component: PracticalinfodashboardComponent },
      { path: "manage-aboutus/basictextdashboard", component: BasictextdashboardComponent },
      { path: "manage-aboutus/courtshistorydashboard", component: CourtshistorydashboardComponent },
      { path: "manage-aboutus/mvdashboard", component: MissionvisiondashboardComponent },
      { path: "manage-aboutus/aboutusdashboard", component: AboutusdashboardComponent },
      //manage Multimedia
      { path: "manage-multimedia/multimediadashboard", component: MultimediadashboardComponent },
      { path: "manage-multimedia/add", component: AddmultimediaComponent },
      { path: "manage-multimedia/update", component: UpdatemultimediaComponent },

      // manage banner
      { path: "manage-banner/bannerdashboard", component: BannedashboardComponent },
      { path: "manage-banner/addbanner", component: AddbannerComponent },
      { path: "manage-banner/updatebanner", component: UpdatebannerComponent },
      //Aboutus - mission vission
      // { path: "manage-mv/add", component: AddfaqComponent },
      // { path: "manage-mv/edit", component: UpdatefaqComponent },

      //Newsletter admin routes
      { path: "edit-subscription", component: EditsubscriptionComponent },
      { path: "edit-logs", component: ViewlogsComponent },
      { path: "view-logs-data", component: ViewlogsdataComponent },
      { path: "edit-template", component: EdittemplateComponent },
      { path: "update-template", component: UpdatetemplateComponent },
      { path: "edit-messages", component: ViewmessagesComponent },
      { path: "reply-message", component: SendreplyComponent },
      { path: "view-replies", component: ViewrepliesComponent },
      { path: "see-replies", component: SeerepliesComponent },

      //manage user
      { path: "add-user", component: AdduserComponent },
      { path: "getall-user", component: GetalluserComponent },
      { path: "managerolepermission", component: ManagerolepermissionComponent },
      { path: "updaterolepermission", component: EditmanagerolepermissionComponent },

      //manageStructure of court page
      {
        path: "manage-structure/structureofcourtdashboard",
        component: StructureofcourtdashboardComponent,
      },
      {
        path: "manage-structure/addstructureofcourtpage",
        component: AddstructurecourtpageComponent,
      },
      {
        path: "manage-structure/updatestructureofcourtpage",
        component: UpdatestructurecourtpageComponent,
      },

      //manage organogram
      { path: "manage-organogram/organogramdashboard", component: OrganogramdashboardComponent },
      { path: "manage-organogram/addorganogram", component: AddorganogramComponent },
      { path: "manage-organogram/updateorganogram", component: UpdateorganogramComponent },

      //Cases and decisions
      { path: "search-cases", component: SearchcasesComponent },
      { path: "edit-cases", component: EditCasesComponent },
      { path: "add-cases", component: CreatenewcasesComponent },
      //manage Judge
      //   {path:"manage-judges/judgedashboard/current",component:JudgedashboardComponent},
      //  { path: "manage-judges/judgedashboard/former", component: JudgedashboardComponent },
      { path: "manage-judges/judgedashboard/:type", component: JudgedashboardComponent },

      { path: "manage-judges/addjudge", component: AddjudgeComponent },
      { path: "manage-judges/updatejudge", component: UpdatejudgeComponent },
      // Footer Admin routes
      // { path: "manage-footer/footerdashboard", component: ManagefooterdashboardComponent },

      //Menu Admin routes
      { path: "manage-menu/menudashboard", component: MenudashboardComponent },
      { path: "manage-menu/add-menu", component: AddmenuComponent },
      { path: "manage-menu/update-menu", component: UpdatemenuComponent },

      //causeList adminn routes
      { path: "manage-case-desicions/causelistdashboard", component: CauselistdashboardComponent },
      { path: "manage-case-desicions/addcauselist", component: AddcauselistComponent },
      { path: "manage-case-desicions/updatecauselist", component: UpdatecauselistComponent },
      //Notice Registration routes
      {
        path: "manage-noticeregistration/noticeregistrationdashboard",
        component: NoticeofregistrationdashboardComponent,
      },
      {
        path: "manage-noticeregistration/add-edit-noticeregistration",
        component: AddnoticeofregistrationComponent,
      },

      { path: "managepressrelease", component: ManagepressreleaseComponent },
      { path: "editpressrelease", component: EditpressreleaseComponent },
      { path: "addpressrelease", component: AddpressreleaseComponent },
      // publication dashboard
      {
        path: "manage-publication/publicationdashboard/:type",
        component: PublicationdashboardComponent,
      },
      {
        path: "manage-publication/add-edit-publication",
        component: AddpublicationdashboardComponent,
      },
      { path: "view-browse-cases", component: ViewbrowsecasesComponent },
      { path: "edit-browse-cases", component: EditbrowsecasesComponent },

      //LegalResource //courtrules
      { path: "manage-legalresource/courtrules", component: CourtrulesdashboardComponent },
      { path: "manage-legalresource/addcourtrules", component: AddcourtrulesComponent },
      { path: "manage-legalresource/updatecourtrules", component: UpdatecourtrulesComponent },
      //LegalResource
      //fulltexttreaties
      {
        path: "manage-legalresource/internationaltreaties/fulltexttreatiesdashboard",
        component: FulltexttreatiesdashboardComponent,
      },
      {
        path: "manage-legalresource/internationaltreaties/addfulltexttreaties",
        component: AddfulltexttreatiesComponent,
      },
      {
        path: "manage-legalresource/internationaltreaties/updatefulltexttreaties",
        component: UpdatefulltexttreatiesComponent,
      },
      //LegalResource//Ractification Status
      {
        path: "manage-legalresource/internationaltreaties/ractificationstatusdashboard",
        component: RactificationstatusdashboardComponent,
      },
      {
        path: "manage-legalresource/internationaltreaties/addractificationstatus",
        component: AddractificationstatusComponent,
      },
      {
        path: "manage-legalresource/internationaltreaties/updateractificationstatus",
        component: UpdateractificationstatusComponent,
      },
      { path: "view-news-articles", component: ViewnewsarticlesComponent },
      { path: "addnewsarticles", component: AddnewsarticlesComponent },
      { path: "editnewsarticle", component: EditnewsarticleComponent },
      { path: "view-announcement", component: ViewannouncementComponent },
      { path: "edit-announcement", component: EditannouncementComponent },
      { path: "add-announcement", component: AddannouncementComponent },
      { path: "view-maintenance-alert", component: ViewmaintenancealertComponent },
      { path: "edit-maintenance-alert", component: EditmaintenancealertComponent },
      { path: "add-maintenance-alert", component: AddmaintenancealertComponent },
      { path: "view-case", component: ViewcaseComponent },
      { path: "addbrowsecase", component: AddbrowsecaseComponent },

      //Events of court
      { path: "viewexternalcourtsessions", component: ViewexternalcourtsessionsComponent },
      { path: "addexternalcourtsession", component: AddexternalcourtsessionsComponent },
      { path: "Editexternalcourtsessions", component: EditexternalcourtsessionsComponent },
      {
        path: "manage-events/upcominghearingdashboard",
        component: UpcominghearingdashboardComponent,
      },
      {
        path: "manage-events/addhearings",
        component: AddhearingComponent,
      },
      { path: "manage-events/updateupcominghearing", component: UpdateupcominghearingComponent },
      {
        path: "manage-eventsofcourt/interantionalconferences",
        component: internationcondashboardComponent,
      },
      {
        path: "manage-eventsofcourt/add-internationalconference",
        component: addinternationalconComponent,
      },
      {
        path: "manage-eventsofcourt/update-internationalconference",
        component: updateinternationalconComponent,
      },
    ],
  },
];
