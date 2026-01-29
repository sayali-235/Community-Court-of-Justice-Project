import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DeleteaboutuscontentComponent } from './deleteaboutuscontent.component';

describe('DeleteaboutuscontentComponent', () => {
  let component: DeleteaboutuscontentComponent;
  let fixture: ComponentFixture<DeleteaboutuscontentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DeleteaboutuscontentComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DeleteaboutuscontentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
