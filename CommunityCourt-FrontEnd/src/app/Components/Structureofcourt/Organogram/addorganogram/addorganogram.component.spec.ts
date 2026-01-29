import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddorganogramComponent } from './addorganogram.component';

describe('AddorganogramComponent', () => {
  let component: AddorganogramComponent;
  let fixture: ComponentFixture<AddorganogramComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddorganogramComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddorganogramComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
