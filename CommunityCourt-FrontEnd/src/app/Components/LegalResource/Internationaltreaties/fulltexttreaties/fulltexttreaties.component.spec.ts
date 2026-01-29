import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FulltexttreatiesComponent } from './fulltexttreaties.component';

describe('FulltexttreatiesComponent', () => {
  let component: FulltexttreatiesComponent;
  let fixture: ComponentFixture<FulltexttreatiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FulltexttreatiesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FulltexttreatiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
