import { TestBed } from '@angular/core/testing';

import { StructureofcourtService } from './structureofcourt.service';

describe('StructureofcourtService', () => {
  let service: StructureofcourtService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StructureofcourtService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
