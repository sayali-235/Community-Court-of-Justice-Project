import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MandatepageComponent } from './mandatepage.component';

describe('MandatepageComponent', () => {
  let component: MandatepageComponent;
  let fixture: ComponentFixture<MandatepageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MandatepageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MandatepageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
