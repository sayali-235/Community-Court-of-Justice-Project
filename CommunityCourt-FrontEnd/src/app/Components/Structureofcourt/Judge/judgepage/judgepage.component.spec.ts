import { ComponentFixture, TestBed } from '@angular/core/testing';

import { JudgepageComponent } from './judgepage.component';

describe('JudgepageComponent', () => {
  let component: JudgepageComponent;
  let fixture: ComponentFixture<JudgepageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [JudgepageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(JudgepageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
