import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BannedashboardComponent } from './bannedashboard.component';

describe('BannedashboardComponent', () => {
  let component: BannedashboardComponent;
  let fixture: ComponentFixture<BannedashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BannedashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BannedashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
