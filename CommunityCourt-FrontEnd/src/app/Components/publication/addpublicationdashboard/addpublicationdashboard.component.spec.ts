import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddpublicationdashboardComponent } from './addpublicationdashboard.component';

describe('AddpublicationdashboardComponent', () => {
  let component: AddpublicationdashboardComponent;
  let fixture: ComponentFixture<AddpublicationdashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddpublicationdashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddpublicationdashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
