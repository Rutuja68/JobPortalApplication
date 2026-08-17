import { TestBed } from '@angular/core/testing';

import { SavedjobService } from './savedjob.service';

describe('SavedjobService', () => {
  let service: SavedjobService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SavedjobService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
