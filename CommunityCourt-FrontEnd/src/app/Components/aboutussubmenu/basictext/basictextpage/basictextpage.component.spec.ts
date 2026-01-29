import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BasictextpageComponent } from './basictextpage.component';

describe('BasictextpageComponent', () => {
  let component: BasictextpageComponent;
  let fixture: ComponentFixture<BasictextpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BasictextpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BasictextpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
