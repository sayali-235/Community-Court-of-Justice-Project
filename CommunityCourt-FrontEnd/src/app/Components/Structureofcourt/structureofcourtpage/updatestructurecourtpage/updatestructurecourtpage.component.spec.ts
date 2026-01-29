import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdatestructurecourtpageComponent } from './updatestructurecourtpage.component';

describe('UpdatestructurecourtpageComponent', () => {
  let component: UpdatestructurecourtpageComponent;
  let fixture: ComponentFixture<UpdatestructurecourtpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdatestructurecourtpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdatestructurecourtpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
