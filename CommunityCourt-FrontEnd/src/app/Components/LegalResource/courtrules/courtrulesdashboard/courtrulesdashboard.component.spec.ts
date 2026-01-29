import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CourtrulesdashboardComponent } from './courtrulesdashboard.component';

describe('CourtrulesdashboardComponent', () => {
  let component: CourtrulesdashboardComponent;
  let fixture: ComponentFixture<CourtrulesdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourtrulesdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CourtrulesdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
