import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OtherpublicationsComponent } from './otherpublications.component';

describe('OtherpublicationsComponent', () => {
  let component: OtherpublicationsComponent;
  let fixture: ComponentFixture<OtherpublicationsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OtherpublicationsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OtherpublicationsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
