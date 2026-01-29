import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpcominghearingdashboardComponent } from './upcominghearingdashboard.component';

describe('UpcominghearingdashboardComponent', () => {
  let component: UpcominghearingdashboardComponent;
  let fixture: ComponentFixture<UpcominghearingdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpcominghearingdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpcominghearingdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
