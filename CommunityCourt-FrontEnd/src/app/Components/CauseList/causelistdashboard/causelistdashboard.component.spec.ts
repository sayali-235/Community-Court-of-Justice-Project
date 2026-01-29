import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CauselistdashboardComponent } from './causelistdashboard.component';

describe('CauselistdashboardComponent', () => {
  let component: CauselistdashboardComponent;
  let fixture: ComponentFixture<CauselistdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CauselistdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CauselistdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
