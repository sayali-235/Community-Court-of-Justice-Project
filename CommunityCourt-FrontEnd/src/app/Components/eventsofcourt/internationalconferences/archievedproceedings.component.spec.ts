import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ArchievedproceedingsComponent } from './archievedproceedings.component';

describe('ArchievedproceedingsComponent', () => {
  let component: ArchievedproceedingsComponent;
  let fixture: ComponentFixture<ArchievedproceedingsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ArchievedproceedingsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ArchievedproceedingsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
