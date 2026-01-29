import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewrepliesComponent } from './viewreplies.component';

describe('ViewrepliesComponent', () => {
  let component: ViewrepliesComponent;
  let fixture: ComponentFixture<ViewrepliesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewrepliesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewrepliesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
