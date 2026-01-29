import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BasictextdashboardComponent } from './basictextdashboard.component';

describe('BasictextdashboardComponent', () => {
  let component: BasictextdashboardComponent;
  let fixture: ComponentFixture<BasictextdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BasictextdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BasictextdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
