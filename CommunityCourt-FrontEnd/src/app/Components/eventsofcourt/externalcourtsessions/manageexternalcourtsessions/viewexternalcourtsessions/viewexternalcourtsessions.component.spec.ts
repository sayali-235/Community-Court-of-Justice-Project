import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewexternalcourtsessionsComponent } from './viewexternalcourtsessions.component';

describe('ViewexternalcourtsessionsComponent', () => {
  let component: ViewexternalcourtsessionsComponent;
  let fixture: ComponentFixture<ViewexternalcourtsessionsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewexternalcourtsessionsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewexternalcourtsessionsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
