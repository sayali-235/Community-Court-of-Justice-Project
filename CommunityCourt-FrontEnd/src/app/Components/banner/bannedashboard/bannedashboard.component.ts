import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { MatCardModule } from "@angular/material/card";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { Banner } from "../../../Model/banner";
import { BannerService } from "../../../Services/homepage/banner.service";
import { APP_CONSTANTS } from "../../../constants";
import { BackButtonComponent } from "../../../shared/back-button/back-button.component";
import { AdminTableComponent } from "../../common/admin-table/admin-table/admin-table.component";
import { MatTooltip } from "@angular/material/tooltip";
import { CommanAlert } from "../../../commonFunctions";

@Component({
  selector: "app-bannedashboard",
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    BackButtonComponent,
    AdminTableComponent,
    MatTooltip,
  ],
  templateUrl: "./bannedashboard.component.html",
  styleUrls: ["./bannedashboard.component.css"],
})
export class BannedashboardComponent implements OnInit {
  deleteUrl = `${APP_CONSTANTS.apiUrls.banner}/DeleteBanner`;
  searchurl = `${APP_CONSTANTS.apiUrls.banner}/Banner`;
  banners: Banner[] = [];

  headers = [{ key: "bannerText", label: "Banner Text" }];

  menusId: number = 1;
  routeurl = "/admin/manage-banner/view";

  constructor(
    private bannerService: BannerService,
    private route: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.queryParamMap.get("id");
    if (id) {
      this.menusId = +id;
    }
    this.loadBanners();
  }

  loadBanners(): void {
    this.bannerService.getBanner().subscribe({
      next: (data: Banner[]) => {
        this.banners = data;
      },
      error: () => {
        CommanAlert("Failed to load banners", "error");
      },
    });
  }
}
