import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CourtrulesComponent } from './courtrules.component';

describe('CourtrulesComponent', () => {
  let component: CourtrulesComponent;
  let fixture: ComponentFixture<CourtrulesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourtrulesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CourtrulesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
