import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditmanagerolepermissionComponent } from './editmanagerolepermission.component';

describe('EditmanagerolepermissionComponent', () => {
  let component: EditmanagerolepermissionComponent;
  let fixture: ComponentFixture<EditmanagerolepermissionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditmanagerolepermissionComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EditmanagerolepermissionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
