import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UpdateractificationstatusComponent } from './updateractificationstatus.component';

describe('UpdateractificationstatusComponent', () => {
  let component: UpdateractificationstatusComponent;
  let fixture: ComponentFixture<UpdateractificationstatusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdateractificationstatusComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdateractificationstatusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
