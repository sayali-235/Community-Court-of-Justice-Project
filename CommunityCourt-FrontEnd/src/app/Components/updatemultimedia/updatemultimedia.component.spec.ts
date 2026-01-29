import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdatemultimediaComponent } from './updatemultimedia.component';

describe('UpdatemultimediaComponent', () => {
  let component: UpdatemultimediaComponent;
  let fixture: ComponentFixture<UpdatemultimediaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdatemultimediaComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdatemultimediaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
