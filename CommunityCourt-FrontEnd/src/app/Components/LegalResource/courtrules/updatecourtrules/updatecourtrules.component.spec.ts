import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdatecourtrulesComponent } from './updatecourtrules.component';

describe('UpdatecourtrulesComponent', () => {
  let component: UpdatecourtrulesComponent;
  let fixture: ComponentFixture<UpdatecourtrulesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdatecourtrulesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdatecourtrulesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
