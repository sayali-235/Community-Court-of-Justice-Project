import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NoticeofregistrationpageComponent } from './noticeofregistrationpage.component';

describe('NoticeofregistrationpageComponent', () => {
  let component: NoticeofregistrationpageComponent;
  let fixture: ComponentFixture<NoticeofregistrationpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NoticeofregistrationpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(NoticeofregistrationpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
