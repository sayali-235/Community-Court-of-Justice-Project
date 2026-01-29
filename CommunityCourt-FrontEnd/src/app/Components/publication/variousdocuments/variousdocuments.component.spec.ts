import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VariousdocumentsComponent } from './variousdocuments.component';

describe('VariousdocumentsComponent', () => {
  let component: VariousdocumentsComponent;
  let fixture: ComponentFixture<VariousdocumentsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VariousdocumentsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(VariousdocumentsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
