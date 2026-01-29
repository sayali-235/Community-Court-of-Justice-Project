import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddaboutusComponent } from './addaboutus.component';

describe('AddaboutusComponent', () => {
  let component: AddaboutusComponent;
  let fixture: ComponentFixture<AddaboutusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddaboutusComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddaboutusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
