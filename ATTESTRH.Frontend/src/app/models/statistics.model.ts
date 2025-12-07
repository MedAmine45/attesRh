export interface StatisticsRequest {
  startDate: Date;
  endDate: Date;
  period: StatisticsPeriod;
}

export enum StatisticsPeriod {
  Week = 1,
  TwoWeeks = 2,
  Month = 3,
  TwoMonths = 4,
  ThreeMonths = 5,
  SixMonths = 6,
  Year = 7
}

export interface AccessStatistics {
  totalAccess: number;
  uniqueUsers: number;
  startDate: Date;
  endDate: Date;
  dailyAccess: DailyAccess[];
}

export interface DailyAccess {
  date: Date;
  count: number;
}

export interface AttestationStatistics {
  startDate: Date;
  endDate: Date;
  totalGenerated: number;
  byType: AttestationTypeStat[];
  dailyData: DailyAttestation[];
}

export interface AttestationTypeStat {
  attestationCode: string;
  attestationNom: string;
  count: number;
  isGrouped: boolean;
}

export interface DailyAttestation {
  date: Date;
  countByType: { [key: string]: number };
}
