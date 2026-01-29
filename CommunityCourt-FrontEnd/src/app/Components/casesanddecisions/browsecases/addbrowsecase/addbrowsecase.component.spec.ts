import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddbrowsecaseComponent } from './addbrowsecase.component';

describe('AddbrowsecaseComponent', () => {
  let component: AddbrowsecaseComponent;
  let fixture: ComponentFixture<AddbrowsecaseComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddbrowsecaseComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddbrowsecaseComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
