import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddexternalcourtsessionsComponent } from './addexternalcourtsessions.component';

describe('AddexternalcourtsessionsComponent', () => {
  let component: AddexternalcourtsessionsComponent;
  let fixture: ComponentFixture<AddexternalcourtsessionsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddexternalcourtsessionsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddexternalcourtsessionsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
