import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdateorganogramComponent } from './updateorganogram.component';

describe('UpdateorganogramComponent', () => {
  let component: UpdateorganogramComponent;
  let fixture: ComponentFixture<UpdateorganogramComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdateorganogramComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdateorganogramComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
