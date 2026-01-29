import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdatejudgeComponent } from './updatejudge.component';

describe('UpdatejudgeComponent', () => {
  let component: UpdatejudgeComponent;
  let fixture: ComponentFixture<UpdatejudgeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdatejudgeComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdatejudgeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
