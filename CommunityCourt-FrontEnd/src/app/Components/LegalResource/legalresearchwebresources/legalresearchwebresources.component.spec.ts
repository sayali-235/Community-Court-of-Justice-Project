import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LegalresearchwebresourcesComponent } from './legalresearchwebresources.component';

describe('LegalresearchwebresourcesComponent', () => {
  let component: LegalresearchwebresourcesComponent;
  let fixture: ComponentFixture<LegalresearchwebresourcesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LegalresearchwebresourcesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LegalresearchwebresourcesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
