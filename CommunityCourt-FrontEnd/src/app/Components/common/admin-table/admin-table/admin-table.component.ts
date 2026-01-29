import { CommonSearchService } from "./../../../../Services/common-search/common-search.service";
import { CommonDeleteService } from "./../../../../Services/common-delete/common-delete.service";
import { CommonModule } from "@angular/common";
import {
  Component,
  ContentChild,
  Input,
  OnInit,
  SimpleChanges,
  TemplateRef,
  ViewChild,
} from "@angular/core";
import { FormsModule } from "@angular/forms";
import { MatIcon } from "@angular/material/icon";
import { MatPaginator } from "@angular/material/paginator";
import { MatTableDataSource, MatTableModule } from "@angular/material/table";
import { MatTooltip } from "@angular/material/tooltip";
import { Router, RouterModule } from "@angular/router";
import { debounceTime, Subject } from "rxjs";
import Swal from "sweetalert2";
import { Language } from "../../../../Model/language";
import { LanguageService } from "../../../../Services/language.service";
import { MatSort, MatSortModule, Sort } from "@angular/material/sort";
import { Menu } from "../../../../Model/menu";
import { Permission } from "../../../../Model/Permissions/permission";

@Component({
  selector: "app-admin-table",
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatPaginator,
    RouterModule,
    MatTooltip,
    FormsModule,
    MatSortModule,
  ],
  templateUrl: "./admin-table.component.html",
  styleUrl: "./admin-table.component.css",
})
export class AdminTableComponent implements OnInit {
  @Input() tableHeaders: { key: string; label: string; disableSort?: boolean }[] = [];
  @Input() tableData: any[] = [];
  @Input() editLink: string = "";
  @Input() addLink: string = "";
  @Input() viewLink: string = "";
  @Input() mannageMessageViewLink: string = "";
  @Input() deleteApiUrl: string = "";
  @Input() idKey: string = "id";
  @Input() isActionsButton: string = "";
  @Input() isEditButton: string = "";
  @Input() isViewButton: string = "";
  @Input() isDeleteButton: string = "";
  @Input() isSearchAPI: string = "";
  @Input() isAddButton: string = "";
  @Input() isSearchParam: string = "";
  @Input() isSortingEnableFromBackend: string = "";

  @Input() viewChildren: ((id: number) => void) | undefined;
  @Input() isViewMenu: boolean | string = false;
  @Input() canDelete?: (row: any) => boolean;
  @Input() permissionFlags!: Permission;

  languageList: Language[] = [];
  displayedColumns: string[] = [];
  filterColumns: string[] = [];
  searchTerms: { [key: string]: string | boolean } = {};
  // private searchSubject = new Subject<{ key: string; value: string }>();
  private searchSubject = new Subject<{ key: string; value: string | boolean }>(); // FIX: Changed value type to string | boolean

  dataSource!: MatTableDataSource<any>;

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  @ViewChild(MatSort) sort!: MatSort;

  sortActiveColumn: string = "";
  sortDirection: "asc" | "desc" | "" = "";

  private currentSort: Sort | null = null; // To store the current sort state

  constructor(
    private router: Router,
    private commonDeleteService: CommonDeleteService,
    private commonSearchService: CommonSearchService,
    private languageService: LanguageService,
  ) {}

  ngOnInit() {
    if (this.isSearchAPI !== "") {
      this.isSortingEnableFromBackend = "true";
    }
    this.displayedColumns = [...this.tableHeaders.map(h => h.key)];
    if (this.isActionsButton === "") {
      this.displayedColumns.push("actions");
    }

    this.dataSource = new MatTableDataSource(this.tableData);

    this.searchSubject.pipe(debounceTime(500)).subscribe(({ key, value }) => {
      this.performSearch(); // Call API with updated filters
    });

    this.getAllLanguages();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes["tableData"] && this.tableData) {
      this.dataSource = new MatTableDataSource(this.tableData);
      // if (this.paginator) {
      //   this.dataSource.paginator = this.paginator;
      // }
      this.applyPaginatorAndSort(); // Apply paginator and sort whenever tableData changes
    }
  }

  // Helper method to apply paginator and sort
  private applyPaginatorAndSort() {
    if (this.paginator) {
      this.dataSource.paginator = this.paginator;
    }
    // if (this.sort && this.isSortingEnableFromBackend === "") {
    if (this.sort && this.isSearchAPI === "") {
      this.dataSource.sort = this.sort;
      // } else if (this.sort && this.isSortingEnableFromBackend !== "") {
    } else if (this.sort && this.isSearchAPI !== "") {
      // If backend sorting, disable default MatTableDataSource sorting
      // We will handle sorting manually via API call
      this.dataSource.sort = null;
    }
  }

  dataValue(header: any, element: any) {
    return header.key.split(".").reduce((obj: any, k: any) => obj && obj[k], element);
  }

  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
    this.applyPaginatorAndSort(); // Apply paginator and sort after view initialization
  }

  onView(id: any): void {
    const selectedRow = this.tableData.find(item => item[this.idKey] === id);
    if (!selectedRow) return;

    this.router.navigate([this.viewLink], {
      queryParams: {
        id: selectedRow.menuId, // Pass the menuId
      },
    });
  }

  onMannageMessageView(id: any) {
    let key: any = {};
    key[this.idKey] = id;

    this.router.navigate([this.mannageMessageViewLink], { queryParams: key });
  }

  onEdit(id: any) {
    let key: any = {};
    key[this.idKey] = id;
    this.router.navigate([this.editLink], { queryParams: key });
  }

  onAdd(parentMenuId: number) {
    this.router.navigate([this.addLink], {
      queryParams: { parentMenuId: parentMenuId },
    });
  }

  onDelete(id: any) {
    console.log("Delete ID:", id); // For debugging

    Swal.fire({
      title: "Are you sure?",
      text: "You won't be able to revert this!",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#3085d6",
      cancelButtonColor: "#d33",
      confirmButtonText: "Yes, delete it!",
    }).then(result => {
      if (result.isConfirmed) {
        this.commonDeleteService.delete(this.deleteApiUrl, this.idKey, id).subscribe({
          next: () => {
            Swal.fire({
              title: "Deleted!",
              text: "Your data has been deleted.",
              icon: "success",
              timer: 3000,
              showConfirmButton: false,
            });

            // Remove the deleted row from the data
            this.tableData = this.tableData.filter(item => item[this.idKey] !== id);
            this.dataSource = new MatTableDataSource(this.tableData);
            this.dataSource.paginator = this.paginator;
            this.applyPaginatorAndSort(); // Reapply paginator and sort
          },
          error: err => {
            console.error("Delete failed", err);
            Swal.fire({
              title: "Error",
              text: "Failed to delete data",
              icon: "error",
              timer: 3000,
              showConfirmButton: false,
            });
          },
        });
      }
    });
  }

  // // Called on input change
  // onSearchChanged(key: string) {
  //   this.searchSubject.next({ key, value: this.searchTerms[key] });
  // }

  // Called on input change
  onSearchChanged(key: string) {
    // No change needed here, as searchTerms[key] is now correctly typed as string | boolean
    this.searchSubject.next({ key, value: this.searchTerms[key] });
  }

  // Replace this with your actual API logic
  performSearch() {
    // const activeFilters = Object.entries(this.searchTerms)
    //   .filter(([_, value]) => value?.trim().length)
    //   .reduce((acc, [key, value]) => ({ ...acc, [key]: value.trim() }), {});

    const activeFilters = Object.entries(this.searchTerms)
      .filter(([_, value]) =>
        typeof value === "string" ? value.trim().length > 0 : value !== null && value !== undefined,
      ) // Filter out empty strings and undefined/null for booleans
      .reduce((acc, [key, value]) => ({ ...acc, [key]: value }), {}); // Use value as is for boolean

    console.log("Search triggered with filters:", activeFilters);

    let queryParams: { [key: string]: any } = { ...activeFilters };

    // Add sorting parameters if backend sorting is enabled
    // if (this.isSortingEnableFromBackend !== "" && this.currentSort && this.currentSort.direction) {
    if (this.isSearchAPI !== "" && this.currentSort && this.currentSort.direction) {
      queryParams["sortBy"] = this.currentSort.active;
      queryParams["SortDirection"] = this.currentSort.direction; // 'asc' or 'desc'
    }

    if (this.isSearchAPI === "") {
      // const filteredTableData = this.tableData.filter(data => {
      //   return Object.entries(activeFilters).every(([key, value]) => {
      //     let keyValue = data[key];
      //     if (keyValue && typeof value === "string") {
      //       if (typeof keyValue === "number") {
      //         keyValue = `${keyValue}`;
      //       }
      //       return keyValue?.toLowerCase().includes(value?.toLowerCase());
      //     } else if (keyValue && typeof keyValue !== "string") {
      //       return keyValue === value;
      //     }
      //     return false;
      //   });
      // });
      // this.dataSource = new MatTableDataSource(this.tableData);

      // Frontend filtering
      const filteredTableData = this.tableData.filter(data => {
        return Object.entries(activeFilters).every(([key, value]) => {
          let keyValue = data[key];

          if (typeof value === "string") {
            // Case-insensitive string search
            if (keyValue && typeof keyValue === "number") {
              keyValue = `${keyValue}`; // Convert number to string for includes
            }
            return keyValue?.toLowerCase().includes(value?.toLowerCase());
          } else if (typeof value === "boolean") {
            // Exact match for boolean
            return keyValue === value;
          }
          return false; // Should not happen for handled types
        });
      });

      this.dataSource = new MatTableDataSource(filteredTableData);
      // if (this.paginator) {
      //   this.dataSource.paginator = this.paginator;
      // }
      this.applyPaginatorAndSort(); // Reapply paginator and sort
    } else {
      // this.commonSearchService
      //   .search(this.isSearchAPI, activeFilters, this.isSearchParam)
      //   .subscribe({
      //     next: response => {
      //       this.dataSource = new MatTableDataSource(response);
      //       if (this.paginator) {
      //         this.dataSource.paginator = this.paginator;
      //       }
      //     },
      //     error: err => {
      //       console.error("Search failed", err);
      //       Swal.fire({
      //         title: "Error",
      //         text: "Failed to search data",
      //         icon: "error",
      //         timer: 3000,
      //         showConfirmButton: false,
      //       });
      //     },
      //   });

      // Backend search and sorting
      this.commonSearchService.search(this.isSearchAPI, queryParams, this.isSearchParam).subscribe({
        next: response => {
          this.dataSource = new MatTableDataSource(response);
          this.applyPaginatorAndSort(); // Reapply paginator and sort
        },
        error: err => {
          console.error("Search failed", err);
          Swal.fire({
            title: "Error",
            text: "Failed to search data",
            icon: "error",
            timer: 3000,
            showConfirmButton: false,
          });
        },
      });
    }
  }

  getAllLanguages(): void {
    this.languageService.getLanguages().subscribe(langs => {
      this.languageList = langs;

      console.log({ languageList: this.languageList });
    });
  }

  onSortChange(sort: Sort): void {
    this.currentSort = sort; // Store the current sort state
    this.sortActiveColumn = sort.active;
    this.sortDirection = sort.direction;

    // if (this.isSortingEnableFromBackend !== "") {
    if (this.isSearchAPI !== "") {
      // If backend sorting is enabled, trigger a new search/API call
      this.performSearch();
    } else {
      // If frontend sorting, MatTableDataSource handles it automatically
      // after dataSource.sort is set in ngAfterViewInit or ngOnChanges
      // No explicit action needed here for client-side sorting beyond storing state
      this.dataSource.sort = this.sort; // Ensure it's re-assigned in case it was nulled out
    }
  }
}
