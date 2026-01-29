import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ExternalcourtsessionsComponent } from './externalcourtsessions.component';

describe('ExternalcourtsessionsComponent', () => {
  let component: ExternalcourtsessionsComponent;
  let fixture: ComponentFixture<ExternalcourtsessionsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ExternalcourtsessionsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ExternalcourtsessionsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
