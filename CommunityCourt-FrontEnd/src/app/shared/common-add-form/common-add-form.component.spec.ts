import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CommonAddFormComponent } from './common-add-form.component';

describe('CommonAddFormComponent', () => {
  let component: CommonAddFormComponent;
  let fixture: ComponentFixture<CommonAddFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CommonAddFormComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CommonAddFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
