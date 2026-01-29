import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdateaboutusComponent } from './updateaboutus.component';

describe('UpdateaboutusComponent', () => {
  let component: UpdateaboutusComponent;
  let fixture: ComponentFixture<UpdateaboutusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdateaboutusComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdateaboutusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
