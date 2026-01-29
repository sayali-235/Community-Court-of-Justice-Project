import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OthereventsComponent } from './otherevents.component';

describe('OthereventsComponent', () => {
  let component: OthereventsComponent;
  let fixture: ComponentFixture<OthereventsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OthereventsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OthereventsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
