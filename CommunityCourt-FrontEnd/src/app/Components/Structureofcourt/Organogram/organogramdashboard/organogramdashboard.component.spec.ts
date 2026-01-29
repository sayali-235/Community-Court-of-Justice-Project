import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrganogramdashboardComponent } from './organogramdashboard.component';

describe('OrganogramdashboardComponent', () => {
  let component: OrganogramdashboardComponent;
  let fixture: ComponentFixture<OrganogramdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrganogramdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OrganogramdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
