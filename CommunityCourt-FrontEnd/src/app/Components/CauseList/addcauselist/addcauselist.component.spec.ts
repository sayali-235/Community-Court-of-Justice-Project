import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddcauselistComponent } from './addcauselist.component';

describe('AddcauselistComponent', () => {
  let component: AddcauselistComponent;
  let fixture: ComponentFixture<AddcauselistComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddcauselistComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddcauselistComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
