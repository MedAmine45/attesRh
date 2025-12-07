export interface AttestationTemplate {
  id: number;
  code: string;
  nom: string;
  description: string;
  isActive: boolean;
}

export interface GenerateAttestationRequest {
  attestationCode: string;
  matriculeTarget?: string;
}

export interface AttestationHistory {
  id: number;
  matricule: string;
  nomCollaborateur: string;
  prenomCollaborateur: string;
  attestationNom: string;
  attestationCode: string;
  generatedAt: Date;
  generatedBy?: string;
  ipAddress: string;
}

export interface AttestationSearchRequest {
  matricule?: string;
  startDate?: Date;
  endDate?: Date;
  attestationCode?: string;
  pageNumber: number;
  pageSize: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}
