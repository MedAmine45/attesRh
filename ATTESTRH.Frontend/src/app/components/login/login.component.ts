import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';
import { AuthService } from '../../services/auth.service';
import { LoginRequest } from '../../models/auth.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonModule,
    CardModule,
    InputTextModule,
    MessageModule
  ],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  matricule = '';
  password = '';
  domain = 'ZCAM';
  loading = false;
  errorMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login(): void {
    if (!this.matricule) {
      this.errorMessage = 'Veuillez saisir votre matricule';
      return;
    }

    if (!this.password) {
      this.errorMessage = 'Veuillez saisir votre mot de passe';
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    const request: LoginRequest = {
      matricule: this.matricule,
      // Note: En production, le mot de passe devrait être envoyé au backend
      // pour authentification. Pour l'instant, on utilise seulement le matricule
    };

    this.authService.login(request).subscribe({
      next: (response) => {
        this.loading = false;
        if (response.roles.includes('Administrateur')) {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/dashboard']);
        }
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage = error.message || 'Identifiants incorrects. Veuillez réessayer.';
      }
    });
  }
}
