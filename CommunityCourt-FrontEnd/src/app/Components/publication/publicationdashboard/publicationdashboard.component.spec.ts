import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PublicationdashboardComponent } from './publicationdashboard.component';

describe('PublicationdashboardComponent', () => {
  let component: PublicationdashboardComponent;
  let fixture: ComponentFixture<PublicationdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PublicationdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PublicationdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
