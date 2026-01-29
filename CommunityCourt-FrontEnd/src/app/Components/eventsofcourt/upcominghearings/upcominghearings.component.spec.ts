import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpcominghearingsComponent } from './upcominghearings.component';

describe('UpcominghearingsComponent', () => {
  let component: UpcominghearingsComponent;
  let fixture: ComponentFixture<UpcominghearingsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpcominghearingsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpcominghearingsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
