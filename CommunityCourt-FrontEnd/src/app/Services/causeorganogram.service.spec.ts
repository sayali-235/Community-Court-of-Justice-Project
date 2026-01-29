import { TestBed } from '@angular/core/testing';

import { CauseorganogramService } from './causeorganogram.service';

describe('CauseorganogramService', () => {
  let service: CauseorganogramService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CauseorganogramService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
