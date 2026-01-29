import { ComponentFixture, TestBed } from "@angular/core/testing";

import { addinternationalconComponent } from "./addinternationalcon.component";

describe("addinternationalconComponent", () => {
  let component: addinternationalconComponent;
  let fixture: ComponentFixture<addinternationalconComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [addinternationalconComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(addinternationalconComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
