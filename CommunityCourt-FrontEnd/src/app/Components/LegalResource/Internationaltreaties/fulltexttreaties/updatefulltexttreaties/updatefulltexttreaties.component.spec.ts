import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdatefulltexttreatiesComponent } from './updatefulltexttreaties.component';

describe('UpdatefulltexttreatiesComponent', () => {
  let component: UpdatefulltexttreatiesComponent;
  let fixture: ComponentFixture<UpdatefulltexttreatiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdatefulltexttreatiesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdatefulltexttreatiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
