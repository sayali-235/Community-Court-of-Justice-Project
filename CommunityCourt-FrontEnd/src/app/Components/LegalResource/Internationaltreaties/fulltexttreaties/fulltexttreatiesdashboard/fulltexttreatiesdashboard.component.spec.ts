import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FulltexttreatiesdashboardComponent } from './fulltexttreatiesdashboard.component';

describe('FulltexttreatiesdashboardComponent', () => {
  let component: FulltexttreatiesdashboardComponent;
  let fixture: ComponentFixture<FulltexttreatiesdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FulltexttreatiesdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FulltexttreatiesdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
