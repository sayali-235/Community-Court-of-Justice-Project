import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CauselistpageComponent } from './causelistpage.component';

describe('CauselistpageComponent', () => {
  let component: CauselistpageComponent;
  let fixture: ComponentFixture<CauselistpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CauselistpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CauselistpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
