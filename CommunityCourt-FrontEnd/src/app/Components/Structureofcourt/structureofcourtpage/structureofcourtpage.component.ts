import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { Structurecontent } from "../../../Model/structureofcourt/structurecontent";
import { StructureofcourtService } from "../../../Services/structureofcourt.service";
import { APP_CONSTANTS } from "../../../constants";
import { AuthService } from "../../../Services/auth/auth.service";
import { Router } from "@angular/router";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-structureofcourtpage",
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: "./structureofcourtpage.component.html",
  styleUrls: ["./structureofcourtpage.component.css"],
  providers: [StructureofcourtService],
})
export class StructureofcourtpageComponent implements OnInit {
  structureContentList: Structurecontent[] = [];
  childrenMap: { [parentId: number]: Structurecontent[] } = {};
  languageId: number = 1;
  authToken: string | null = null;
  toggleVisibilityMap: { [key: string]: boolean } = {};

  constructor(
    private structureService: StructureofcourtService,
    private authService: AuthService,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.authService.authToken$.subscribe(token => {
      this.authToken = token;
    });
    const storedLanguage = localStorage.getItem("language");
    this.languageId = storedLanguage ? parseInt(storedLanguage) : 1;
    this.structureService.getStructureContent().subscribe({
      next: data => {
        const allItems = data.filter(item => item.languageId === this.languageId);
        // Only parents where parentMenuId is null
        this.structureContentList = allItems.filter(item => item.structureContentParentId == null);
        // Fetch children for each parent and store in childrenMap
        this.structureContentList.forEach(parent => {
          this.structureService.getContentByStructureContentParentId(parent.id!).subscribe({
            next: children => {
              this.childrenMap[parent.id!] = children.filter(
                child => child.languageId === this.languageId,
              );
            },
            error: err => console.error(`Error fetching children for parent ${parent.id}`, err),
          });
        });
      },
      error: err => {
        console.error("Error loading structure content", err);
      },
    });
  }

  toggleVisibility(
    id: number,
    columnName: "planningMonitoringAndInformation" | "communicationAndInformation",
  ): void {
    const clickedKey = `${id}_${columnName}`;
    const isOpen = this.toggleVisibilityMap[clickedKey];
    this.toggleVisibilityMap[`${id}_planningMonitoringAndInformation`] = false;
    this.toggleVisibilityMap[`${id}_communicationAndInformation`] = false;
    if (!isOpen) this.toggleVisibilityMap[clickedKey] = true;
  }

  getImageUrl(imagePath: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }

  goToDetailPage(id: number | undefined): void {
    if (id) this.router.navigate([`/structureofcourtdetailpage/${id}`]);
  }
}
