import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddnoticeofregistrationComponent } from './addnoticeofregistration.component';

describe('AddnoticeofregistrationComponent', () => {
  let component: AddnoticeofregistrationComponent;
  let fixture: ComponentFixture<AddnoticeofregistrationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddnoticeofregistrationComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddnoticeofregistrationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
