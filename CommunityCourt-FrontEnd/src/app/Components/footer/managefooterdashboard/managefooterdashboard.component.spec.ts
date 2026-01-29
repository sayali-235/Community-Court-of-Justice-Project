import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ManagefooterdashboardComponent } from './managefooterdashboard.component';

describe('ManagefooterdashboardComponent', () => {
  let component: ManagefooterdashboardComponent;
  let fixture: ComponentFixture<ManagefooterdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ManagefooterdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ManagefooterdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
