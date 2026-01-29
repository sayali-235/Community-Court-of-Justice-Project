import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RactificationstatusdashboardComponent } from './ractificationstatusdashboard.component';

describe('RactificationstatusdashboardComponent', () => {
  let component: RactificationstatusdashboardComponent;
  let fixture: ComponentFixture<RactificationstatusdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RactificationstatusdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RactificationstatusdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
