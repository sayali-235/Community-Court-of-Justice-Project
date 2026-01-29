import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddractificationstatusComponent } from './addractificationstatus.component';

describe('AddractificationstatusComponent', () => {
  let component: AddractificationstatusComponent;
  let fixture: ComponentFixture<AddractificationstatusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddractificationstatusComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddractificationstatusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
