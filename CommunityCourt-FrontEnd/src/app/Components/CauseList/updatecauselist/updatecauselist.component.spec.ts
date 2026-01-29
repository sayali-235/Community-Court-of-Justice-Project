import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdatecauselistComponent } from './updatecauselist.component';

describe('UpdatecauselistComponent', () => {
  let component: UpdatecauselistComponent;
  let fixture: ComponentFixture<UpdatecauselistComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdatecauselistComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdatecauselistComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
