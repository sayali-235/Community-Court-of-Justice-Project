import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddhearingComponent } from './addhearing.component';

describe('AddhearingComponent', () => {
  let component: AddhearingComponent;
  let fixture: ComponentFixture<AddhearingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddhearingComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddhearingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
