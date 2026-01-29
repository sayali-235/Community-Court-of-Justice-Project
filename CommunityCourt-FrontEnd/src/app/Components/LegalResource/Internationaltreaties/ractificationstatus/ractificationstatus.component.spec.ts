import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RactificationstatusComponent } from './ractificationstatus.component';

describe('RactificationstatusComponent', () => {
  let component: RactificationstatusComponent;
  let fixture: ComponentFixture<RactificationstatusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RactificationstatusComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RactificationstatusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
