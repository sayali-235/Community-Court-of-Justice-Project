import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditexternalcourtsessionsComponent } from './editexternalcourtsessions.component';

describe('EditexternalcourtsessionsComponent', () => {
  let component: EditexternalcourtsessionsComponent;
  let fixture: ComponentFixture<EditexternalcourtsessionsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditexternalcourtsessionsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EditexternalcourtsessionsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
