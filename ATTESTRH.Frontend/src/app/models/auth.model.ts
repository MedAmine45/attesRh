export interface LoginRequest {
  matricule: string;
}

export interface LoginResponse {
  token: string;
  matricule: string;
  nom: string;
  prenom: string;
  roles: string[];
  eds: string[];
  expiresAt: Date;
}

export interface TokenValidationResult {
  isValid: boolean;
  matricule: string;
  roles: string[];
}
