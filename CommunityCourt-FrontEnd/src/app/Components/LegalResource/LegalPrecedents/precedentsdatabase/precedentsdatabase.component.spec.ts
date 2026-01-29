import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PrecedentsdatabaseComponent } from './precedentsdatabase.component';

describe('PrecedentsdatabaseComponent', () => {
  let component: PrecedentsdatabaseComponent;
  let fixture: ComponentFixture<PrecedentsdatabaseComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PrecedentsdatabaseComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PrecedentsdatabaseComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
