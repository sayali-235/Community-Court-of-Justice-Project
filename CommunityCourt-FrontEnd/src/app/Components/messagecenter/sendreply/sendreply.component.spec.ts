import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SendreplyComponent } from './sendreply.component';

describe('SendreplyComponent', () => {
  let component: SendreplyComponent;
  let fixture: ComponentFixture<SendreplyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SendreplyComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SendreplyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
