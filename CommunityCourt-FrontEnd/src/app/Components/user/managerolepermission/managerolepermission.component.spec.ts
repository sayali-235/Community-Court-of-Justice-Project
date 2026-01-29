import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ManagerolepermissionComponent } from './managerolepermission.component';

describe('ManagerolepermissionComponent', () => {
  let component: ManagerolepermissionComponent;
  let fixture: ComponentFixture<ManagerolepermissionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ManagerolepermissionComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ManagerolepermissionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
