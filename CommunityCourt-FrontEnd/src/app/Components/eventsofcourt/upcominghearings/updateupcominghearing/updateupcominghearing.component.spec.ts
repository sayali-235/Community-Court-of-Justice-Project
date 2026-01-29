import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdateupcominghearingComponent } from './updateupcominghearing.component';

describe('UpdateupcominghearingComponent', () => {
  let component: UpdateupcominghearingComponent;
  let fixture: ComponentFixture<UpdateupcominghearingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdateupcominghearingComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdateupcominghearingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
