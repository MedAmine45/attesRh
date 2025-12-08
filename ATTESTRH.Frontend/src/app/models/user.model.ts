export interface User {
  id: number;
  matricule: string;
  nom: string;
  prenom: string;
  civilite: string;
  dateNaissance: Date;
  lieuNaissance: string;
  poste: string;
  uo: string;
  direction: string;
  lieuTravail: string;
  dateAffiliationMutuelle: Date;
  adressePostale: string;
  ancienneteCR: number;
  ancienneteGroupe: number;
  tempsTravail: number;
  isActive: boolean;
  roles: string[];
}

export interface UserProfile {
  matricule: string;
  nom: string;
  prenom: string;
  nomComplet: string;
  poste: string;
  lieuTravail: string;
  dateEmbauche?: string;
  contractHistory: ContractHistory[];
  formations: Formation[];
}

export interface ContractHistory {
  typeContrat: string;
  dateDebut: Date;
  dateFin?: Date;
  poste: string;
  uo: string;
  direction: string;
}

export interface Formation {
  nom: string;
  diplome: string;
  dateObtention: Date;
  lieuObtention: string;
}
