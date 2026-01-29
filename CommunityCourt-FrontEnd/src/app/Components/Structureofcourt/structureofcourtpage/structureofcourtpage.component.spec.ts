import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StructureofcourtpageComponent } from './structureofcourtpage.component';

describe('StructureofcourtpageComponent', () => {
  let component: StructureofcourtpageComponent;
  let fixture: ComponentFixture<StructureofcourtpageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StructureofcourtpageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(StructureofcourtpageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
