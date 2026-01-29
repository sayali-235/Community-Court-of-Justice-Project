import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrganogrampageComponent } from './organogrampage.component';

describe('OrganogrampageComponent', () => {
  let component: OrganogrampageComponent;
  let fixture: ComponentFixture<OrganogrampageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrganogrampageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OrganogrampageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
