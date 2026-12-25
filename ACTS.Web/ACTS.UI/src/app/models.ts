export interface Person {
  personId: number;
  name: string;
  currentRank: string | null;
  currentDutyTitle: string | null;
  careerStartDate: string | null;
  careerEndDate: string | null;
}

export interface AstronautDuty {
  id: number;
  rank: string;
  dutyTitle: string;
  dutyStartDate: string;
  dutyEndDate: string | null;
}

export interface Career {
  person: Person;
  astronautDuties: AstronautDuty[];
}

export interface NewDuty {
  name: string;
  rank: string;
  dutyTitle: string;
  dutyStartDate: string;
}

export type PersonStatus = 'active' | 'retired' | 'none';

export const RETIRED = 'RETIRED';

export function statusOf(person: Person): PersonStatus {
  if (!person.careerStartDate) return 'none';
  return person.currentDutyTitle?.toUpperCase() === RETIRED ? 'retired' : 'active';
}
