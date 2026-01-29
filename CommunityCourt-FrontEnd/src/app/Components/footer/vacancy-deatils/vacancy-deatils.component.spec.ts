import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VacancyDeatilsComponent } from './vacancy-deatils.component';

describe('VacancyDeatilsComponent', () => {
  let component: VacancyDeatilsComponent;
  let fixture: ComponentFixture<VacancyDeatilsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VacancyDeatilsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(VacancyDeatilsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
