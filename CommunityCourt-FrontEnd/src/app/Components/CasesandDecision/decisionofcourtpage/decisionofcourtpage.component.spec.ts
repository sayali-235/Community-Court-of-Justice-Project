import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DecisionofcourtpageComponent } from './decisionofcourtpage.component';

describe('DecisionofcourtpageComponent', () => {
  let component: DecisionofcourtpageComponent;
  let fixture: ComponentFixture<DecisionofcourtpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DecisionofcourtpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DecisionofcourtpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
