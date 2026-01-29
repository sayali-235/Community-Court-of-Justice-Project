import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MissionvisiondashboardComponent } from './missionvisiondashboard.component';

describe('MissionvisiondashboardComponent', () => {
  let component: MissionvisiondashboardComponent;
  let fixture: ComponentFixture<MissionvisiondashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MissionvisiondashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MissionvisiondashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
