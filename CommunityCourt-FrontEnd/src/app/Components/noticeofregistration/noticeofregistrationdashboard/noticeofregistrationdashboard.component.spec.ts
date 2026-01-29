import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NoticeofregistrationdashboardComponent } from './noticeofregistrationdashboard.component';

describe('NoticeofregistrationdashboardComponent', () => {
  let component: NoticeofregistrationdashboardComponent;
  let fixture: ComponentFixture<NoticeofregistrationdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NoticeofregistrationdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(NoticeofregistrationdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
