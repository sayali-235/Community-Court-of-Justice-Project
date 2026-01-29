import { ComponentFixture, TestBed } from "@angular/core/testing";

import { updateinternationalconComponent } from "./updateinternationalcon.component";

describe("updateinternationalconComponent", () => {
  let component: updateinternationalconComponent;
  let fixture: ComponentFixture<updateinternationalconComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [updateinternationalconComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(updateinternationalconComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
