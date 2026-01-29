import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MissionvisionpageComponent } from './missionvisionpage.component';

describe('MissionvisionpageComponent', () => {
  let component: MissionvisionpageComponent;
  let fixture: ComponentFixture<MissionvisionpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MissionvisionpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MissionvisionpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
