import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddfaqComponent } from './addfaq.component';

describe('AddfaqComponent', () => {
  let component: AddfaqComponent;
  let fixture: ComponentFixture<AddfaqComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddfaqComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddfaqComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
