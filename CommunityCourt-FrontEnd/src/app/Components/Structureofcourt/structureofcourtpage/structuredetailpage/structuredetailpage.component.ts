import { Component, OnInit } from "@angular/core";
import { Structurecontent } from "../../../../Model/structureofcourt/structurecontent";
import { ActivatedRoute, RouterModule } from "@angular/router";
import { StructureofcourtService } from "../../../../Services/structureofcourt.service";
import { APP_CONSTANTS } from "../../../../constants";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";

@Component({
  selector: "app-structuredetailpage",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: "./structuredetailpage.component.html",
  styleUrls: ["./structuredetailpage.component.css"],
})
export class StructuredetailpageComponent implements OnInit {
  structureList: Structurecontent[] = [];
  selectedStructure?: Structurecontent;
  languageId: number = 1;
  expandedItems: { [key: number]: boolean } = {};

  constructor(
    private structureService: StructureofcourtService,
    private activatedRoute: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    this.languageId = parseInt(localStorage.getItem("language") || "1");

    const id = this.activatedRoute.snapshot.paramMap.get("id");
    if (id) {
      const parentId = Number(id);
      this.getParentStructure(parentId); // Show parent details
      this.getChildStructures(parentId); // Show child list
    }
  }
  getParentStructure(id: number): void {
    this.structureService.getStructureContentById(id).subscribe(data => {
      if (data.languageId === this.languageId) {
        this.selectedStructure = data;
      } else {
        this.selectedStructure = undefined;
      }
    });
  }

  getChildStructures(parentId: number): void {
    this.structureService.getContentByStructureContentParentId(parentId).subscribe(data => {
      this.structureList = data.filter(item => item.languageId === this.languageId);
    });
  }
  toggleExpand(id: number, event: MouseEvent): void {
    event.stopPropagation();
    this.expandedItems[id] = !this.expandedItems[id];
  }
  getImageUrl(imagePath: string): string {
    return `${APP_CONSTANTS.apiBaseUrl}/${imagePath}`;
  }
}
