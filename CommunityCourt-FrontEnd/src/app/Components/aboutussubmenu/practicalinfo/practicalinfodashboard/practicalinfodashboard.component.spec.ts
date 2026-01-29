import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PracticalinfodashboardComponent } from './practicalinfodashboard.component';

describe('PracticalinfodashboardComponent', () => {
  let component: PracticalinfodashboardComponent;
  let fixture: ComponentFixture<PracticalinfodashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PracticalinfodashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PracticalinfodashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
