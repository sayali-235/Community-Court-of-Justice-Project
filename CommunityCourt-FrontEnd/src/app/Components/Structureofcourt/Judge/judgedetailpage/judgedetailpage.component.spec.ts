import { ComponentFixture, TestBed } from '@angular/core/testing';

import { JudgedetailpageComponent } from './judgedetailpage.component';

describe('JudgedetailpageComponent', () => {
  let component: JudgedetailpageComponent;
  let fixture: ComponentFixture<JudgedetailpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [JudgedetailpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(JudgedetailpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
