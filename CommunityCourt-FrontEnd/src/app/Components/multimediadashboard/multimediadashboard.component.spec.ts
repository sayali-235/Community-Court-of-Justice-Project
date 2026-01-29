import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MultimediadashboardComponent } from './multimediadashboard.component';

describe('MultimediadashboardComponent', () => {
  let component: MultimediadashboardComponent;
  let fixture: ComponentFixture<MultimediadashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MultimediadashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MultimediadashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
