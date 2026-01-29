import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SeerepliesComponent } from './seereplies.component';

describe('SeerepliesComponent', () => {
  let component: SeerepliesComponent;
  let fixture: ComponentFixture<SeerepliesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SeerepliesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SeerepliesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
