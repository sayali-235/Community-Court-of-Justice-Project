import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AboutusdashboardComponent } from './aboutusdashboard.component';

describe('AboutusdashboardComponent', () => {
  let component: AboutusdashboardComponent;
  let fixture: ComponentFixture<AboutusdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AboutusdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AboutusdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
