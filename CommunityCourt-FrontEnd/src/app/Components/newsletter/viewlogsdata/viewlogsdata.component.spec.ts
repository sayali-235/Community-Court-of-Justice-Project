import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewlogsdataComponent } from './viewlogsdata.component';

describe('ViewlogsdataComponent', () => {
  let component: ViewlogsdataComponent;
  let fixture: ComponentFixture<ViewlogsdataComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewlogsdataComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewlogsdataComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
