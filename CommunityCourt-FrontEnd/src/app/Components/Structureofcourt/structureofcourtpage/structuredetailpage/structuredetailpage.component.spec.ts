import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StructuredetailpageComponent } from './structuredetailpage.component';

describe('StructuredetailpageComponent', () => {
  let component: StructuredetailpageComponent;
  let fixture: ComponentFixture<StructuredetailpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StructuredetailpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(StructuredetailpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
