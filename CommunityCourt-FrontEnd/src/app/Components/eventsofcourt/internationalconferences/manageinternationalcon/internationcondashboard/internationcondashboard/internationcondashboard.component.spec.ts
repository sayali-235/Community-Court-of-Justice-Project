import { ComponentFixture, TestBed } from "@angular/core/testing";

import { internationcondashboardComponent } from "./internationcondashboard.component";

describe("internationcondashboardComponent", () => {
  let component: internationcondashboardComponent;
  let fixture: ComponentFixture<internationcondashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [internationcondashboardComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(internationcondashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
