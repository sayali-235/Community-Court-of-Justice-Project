import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StructureofcourtdashboardComponent } from './structureofcourtdashboard.component';

describe('StructureofcourtdashboardComponent', () => {
  let component: StructureofcourtdashboardComponent;
  let fixture: ComponentFixture<StructureofcourtdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StructureofcourtdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(StructureofcourtdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
