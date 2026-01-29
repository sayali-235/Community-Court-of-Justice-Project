import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CourtshistorydashboardComponent } from './courtshistorydashboard.component';

describe('CourtshistorydashboardComponent', () => {
  let component: CourtshistorydashboardComponent;
  let fixture: ComponentFixture<CourtshistorydashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourtshistorydashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CourtshistorydashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
