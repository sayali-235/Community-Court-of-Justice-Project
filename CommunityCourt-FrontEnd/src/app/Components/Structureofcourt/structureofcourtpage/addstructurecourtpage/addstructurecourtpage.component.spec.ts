import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddstructurecourtpageComponent } from './addstructurecourtpage.component';

describe('AddstructurecourtpageComponent', () => {
  let component: AddstructurecourtpageComponent;
  let fixture: ComponentFixture<AddstructurecourtpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddstructurecourtpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddstructurecourtpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
