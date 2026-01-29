import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddfulltexttreatiesComponent } from './addfulltexttreaties.component';

describe('AddfulltexttreatiesComponent', () => {
  let component: AddfulltexttreatiesComponent;
  let fixture: ComponentFixture<AddfulltexttreatiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddfulltexttreatiesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddfulltexttreatiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
