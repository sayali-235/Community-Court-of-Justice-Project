import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdatebannerComponent } from './updatebanner.component';

describe('UpdatebannerComponent', () => {
  let component: UpdatebannerComponent;
  let fixture: ComponentFixture<UpdatebannerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdatebannerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdatebannerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
