import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CourtshistorypageComponent } from './courtshistorypage.component';

describe('CourtshistorypageComponent', () => {
  let component: CourtshistorypageComponent;
  let fixture: ComponentFixture<CourtshistorypageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourtshistorypageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CourtshistorypageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
