import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MediafilepageComponent } from './mediafilepage.component';

describe('MediafilepageComponent', () => {
  let component: MediafilepageComponent;
  let fixture: ComponentFixture<MediafilepageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MediafilepageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MediafilepageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
