import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TableModule } from 'primeng/table';
import { ToolbarModule } from 'primeng/toolbar';
import { TabViewModule } from 'primeng/tabview';
import { ChartModule } from 'primeng/chart';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { InputTextModule } from 'primeng/inputtext';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { AuthService } from '../../services/auth.service';
import { StatisticsService } from '../../services/statistics.service';
import { AttestationService } from '../../services/attestation.service';
import {
  StatisticsRequest,
  StatisticsPeriod,
  AccessStatistics,
  AttestationStatistics
} from '../../models/statistics.model';
import {
  AttestationSearchRequest,
  AttestationHistory,
  PagedResult
} from '../../models/attestation.model';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonModule,
    CardModule,
    TableModule,
    ToolbarModule,
    TabViewModule,
    ChartModule,
    DropdownModule,
    CalendarModule,
    InputTextModule,
    ToastModule
  ],
  providers: [MessageService],
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.scss']
})
export class AdminComponent implements OnInit {
  // Statistiques
  accessStats: AccessStatistics | null = null;
  attestationStats: AttestationStatistics | null = null;

  // Recherche d'historique
  searchMatricule = '';
  selectedAttestation = '';
  searchResults: PagedResult<AttestationHistory> | null = null;

  // Filtres de période
  periods = [
    { label: '1 semaine', value: StatisticsPeriod.Week },
    { label: '2 semaines', value: StatisticsPeriod.TwoWeeks },
    { label: '1 mois', value: StatisticsPeriod.Month },
    { label: '2 mois', value: StatisticsPeriod.TwoMonths },
    { label: '3 mois', value: StatisticsPeriod.ThreeMonths },
    { label: '6 mois', value: StatisticsPeriod.SixMonths },
    { label: '1 an', value: StatisticsPeriod.Year }
  ];

  selectedPeriod = StatisticsPeriod.Month;
  startDate: Date = new Date();
  endDate: Date = new Date();

  // Graphiques
  accessChartData: any;
  attestationChartData: any;
  weeklyChartData: any;
  chartOptions: any;

  // Statistiques simulées (à remplacer par des vraies données du backend)
  mockStats = {
    homepage: { '12months': 3678, '3months': 926, '1month': 379 },
    admin: { '12months': 262, '3months': 75, '1month': 36 },
    carte_demarchage: { '12months': 1077, '3months': 344, '1month': 225 },
    employeur: { '12months': 2125, '3months': 650, '1month': 205 },
    mutuelle: { '12months': 666, '3months': 219, '1month': 87 },
    historique_contrats: { '12months': 572, '3months': 165, '1month': 60 },
    orias: { '12months': 925, '3months': 211, '1month': 82 }
  };

  loading = false;

  constructor(
    private authService: AuthService,
    private statisticsService: StatisticsService,
    private attestationService: AttestationService,
    private messageService: MessageService,
    private router: Router
  ) {
    this.initializeDates();
  }

  ngOnInit(): void {
    this.loadStatistics();
    this.initializeWeeklyChart();
  }

  initializeDates(): void {
    this.endDate = new Date();
    this.startDate = new Date();
    this.startDate.setMonth(this.startDate.getMonth() - 1);
  }

  loadStatistics(): void {
    this.loading = true;

    const request: StatisticsRequest = {
      startDate: this.startDate,
      endDate: this.endDate,
      period: this.selectedPeriod
    };

    this.statisticsService.getAccessStatistics(request).subscribe({
      next: (stats) => {
        this.accessStats = stats;
        this.updateAccessChart();
      },
      error: (error) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: 'Impossible de charger les statistiques d\'accès'
        });
      }
    });

    this.statisticsService.getAttestationStatistics(request).subscribe({
      next: (stats) => {
        this.attestationStats = stats;
        this.updateAttestationChart();
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: 'Impossible de charger les statistiques d\'attestations'
        });
      }
    });
  }

  updateAccessChart(): void {
    if (!this.accessStats) return;

    const labels = this.accessStats.dailyAccess.map(d =>
      new Date(d.date).toLocaleDateString('fr-FR')
    );
    const data = this.accessStats.dailyAccess.map(d => d.count);

    this.accessChartData = {
      labels: labels,
      datasets: [
        {
          label: 'Nombre d\'accès',
          data: data,
          fill: false,
          borderColor: '#42A5F5',
          tension: 0.4
        }
      ]
    };

    this.chartOptions = {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          display: true
        }
      }
    };
  }

  updateAttestationChart(): void {
    if (!this.attestationStats) return;

    const datasets: any[] = [];
    const colors = ['#42A5F5', '#66BB6A', '#FFA726', '#EF5350', '#AB47BC'];

    this.attestationStats.byType.forEach((type, index) => {
      const data = this.attestationStats!.dailyData.map(d =>
        d.countByType[type.attestationCode] || 0
      );

      datasets.push({
        label: type.attestationNom,
        data: data,
        fill: false,
        borderColor: colors[index % colors.length],
        tension: 0.4
      });
    });

    const labels = this.attestationStats.dailyData.map(d =>
      new Date(d.date).toLocaleDateString('fr-FR')
    );

    this.attestationChartData = {
      labels: labels,
      datasets: datasets
    };
  }

  exportStatistics(): void {
    const request: StatisticsRequest = {
      startDate: this.startDate,
      endDate: this.endDate,
      period: this.selectedPeriod
    };

    this.statisticsService.exportStatistics(request).subscribe({
      next: (blob) => {
        const filename = `Statistiques_${new Date().getTime()}.xlsx`;
        this.statisticsService.downloadExport(blob, filename);
        this.messageService.add({
          severity: 'success',
          summary: 'Succès',
          detail: 'Export réalisé avec succès'
        });
      },
      error: (error) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: 'Erreur lors de l\'export'
        });
      }
    });
  }

  searchHistory(): void {
    if (!this.searchMatricule) {
      this.messageService.add({
        severity: 'warn',
        summary: 'Attention',
        detail: 'Veuillez saisir un matricule'
      });
      return;
    }

    const request: AttestationSearchRequest = {
      matricule: this.searchMatricule,
      pageNumber: 1,
      pageSize: 20
    };

    this.attestationService.searchHistory(request).subscribe({
      next: (results) => {
        this.searchResults = results;
      },
      error: (error) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Erreur',
          detail: 'Erreur lors de la recherche'
        });
      }
    });
  }

  getStatValue(page: string, period: string): number {
    const stats = this.mockStats[page as keyof typeof this.mockStats];
    return stats ? stats[period as keyof typeof stats] : 0;
  }

  createAttestation(): void {
    if (!this.searchMatricule) {
      this.messageService.add({
        severity: 'warn',
        summary: 'Attention',
        detail: 'Veuillez saisir un matricule'
      });
      return;
    }

    const attestationCode = this.selectedAttestation || 'EMPLOYEUR';

    this.messageService.add({
      severity: 'info',
      summary: 'Information',
      detail: `Création de l'attestation ${attestationCode} pour le matricule ${this.searchMatricule}`
    });

    // TODO: Implémenter la logique de création d'attestation pour un utilisateur
  }

  initializeWeeklyChart(): void {
    // Données simulées pour le graphique hebdomadaire
    const weeks = [];
    const data = [];

    for (let i = 52; i >= 0; i--) {
      const date = new Date();
      date.setDate(date.getDate() - (i * 7));
      weeks.push(`S${52 - i}`);
      data.push(Math.floor(Math.random() * 100) + 20);
    }

    this.weeklyChartData = {
      labels: weeks,
      datasets: [
        {
          label: 'Nombre d\'accès',
          data: data,
          fill: false,
          borderColor: '#009B77',
          tension: 0.4,
          pointRadius: 2
        }
      ]
    };

    this.chartOptions = {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          display: true,
          position: 'top'
        }
      },
      scales: {
        y: {
          beginAtZero: true
        }
      }
    };
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
