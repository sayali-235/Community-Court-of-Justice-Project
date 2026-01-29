import { ComponentFixture, TestBed } from '@angular/core/testing';

import { JudgedashboardComponent } from './judgedashboard.component';

describe('JudgedashboardComponent', () => {
  let component: JudgedashboardComponent;
  let fixture: ComponentFixture<JudgedashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [JudgedashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(JudgedashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
