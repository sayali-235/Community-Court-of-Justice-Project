import { TestBed } from '@angular/core/testing';

import { LegalResourceService } from './legal-resource.service';

describe('LegalResourceService', () => {
  let service: LegalResourceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LegalResourceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
