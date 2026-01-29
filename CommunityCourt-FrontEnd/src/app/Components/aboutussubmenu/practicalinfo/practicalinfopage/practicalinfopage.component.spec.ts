import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PracticalinfopageComponent } from './practicalinfopage.component';

describe('PracticalinfopageComponent', () => {
  let component: PracticalinfopageComponent;
  let fixture: ComponentFixture<PracticalinfopageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PracticalinfopageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PracticalinfopageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
