import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddcourtrulesComponent } from './addcourtrules.component';

describe('AddcourtrulesComponent', () => {
  let component: AddcourtrulesComponent;
  let fixture: ComponentFixture<AddcourtrulesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddcourtrulesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddcourtrulesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
