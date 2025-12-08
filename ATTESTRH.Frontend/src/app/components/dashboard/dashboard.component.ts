import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TableModule } from 'primeng/table';
import { ToolbarModule } from 'primeng/toolbar';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { AuthService } from '../../services/auth.service';
import { AttestationService } from '../../services/attestation.service';
import { UserService } from '../../services/user.service';
import { PdfGeneratorService } from '../../services/pdf-generator.service';
import { AttestationTemplate, AttestationHistory } from '../../models/attestation.model';
import { UserProfile } from '../../models/user.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    ButtonModule,
    CardModule,
    TableModule,
    ToolbarModule,
    ToastModule
  ],
  providers: [MessageService],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  userProfile: UserProfile | null = null;
  templates: AttestationTemplate[] = [];
  history: AttestationHistory[] = [];
  loading = false;

  constructor(
    private authService: AuthService,
    private attestationService: AttestationService,
    private userService: UserService,
    private pdfGeneratorService: PdfGeneratorService,
    private messageService: MessageService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadUserProfile();
    this.loadTemplates();
    this.loadHistory();
  }

  loadUserProfile(): void {
    this.userService.getProfile().subscribe({
      next: (profile) => {
        this.userProfile = profile;
      },
      error: (error) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: 'Impossible de charger le profil utilisateur'
        });
      }
    });
  }

  loadTemplates(): void {
    this.attestationService.getTemplates().subscribe({
      next: (templates) => {
        this.templates = templates;
      },
      error: (error) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: 'Impossible de charger les modèles d\'attestations'
        });
      }
    });
  }

  loadHistory(): void {
    this.attestationService.getHistory(10).subscribe({
      next: (history) => {
        this.history = history;
      },
      error: (error) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: 'Impossible de charger l\'historique'
        });
      }
    });
  }

  generateAttestation(template: AttestationTemplate): void {
    this.loading = true;

    this.attestationService.generateAttestation({
      attestationCode: template.code
    }).subscribe({
      next: (blob) => {
        this.loading = false;
        const filename = `attestation_${template.code}_${new Date().getTime()}.pdf`;
        this.attestationService.downloadAttestation(blob, filename);
        this.messageService.add({
          severity: 'success',
          summary: 'Succès',
          detail: 'Attestation générée avec succès'
        });
        this.loadHistory();
      },
      error: (error) => {
        this.loading = false;
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: error.message || 'Erreur lors de la génération de l\'attestation'
        });
      }
    });
  }

  generateAttestationByType(type: string): void {
    if (!this.userProfile) {
      this.messageService.add({
        severity: 'error',
        summary: 'Erreur',
        detail: 'Profil utilisateur non chargé'
      });
      return;
    }

    this.loading = true;

    // Générer le PDF localement avec pdfmake
    try {
      if (type === 'employeur') {
        this.pdfGeneratorService.generateAttestationEmployeur(this.userProfile);
        this.messageService.add({
          severity: 'success',
          summary: 'Succès',
          detail: 'Attestation employeur générée avec succès'
        });
      } else if (type === 'mutuelle') {
        this.pdfGeneratorService.generateAttestationMutuelle(this.userProfile);
        this.messageService.add({
          severity: 'success',
          summary: 'Succès',
          detail: 'Attestation mutuelle générée avec succès'
        });
      } else {
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: 'Type d\'attestation non reconnu'
        });
      }

      this.loading = false;
      this.loadHistory();
    } catch (error: any) {
      this.loading = false;
      this.messageService.add({
        severity: 'error',
        summary: 'Erreur',
        detail: error.message || 'Erreur lors de la génération de l\'attestation'
      });
    }
  }

  scrollToAttestations(): void {
    const element = document.getElementById('attestations-section');
    if (element) {
      element.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
