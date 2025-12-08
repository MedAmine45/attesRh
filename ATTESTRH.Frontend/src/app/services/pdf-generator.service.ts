import { Injectable } from '@angular/core';
import * as pdfMake from 'pdfmake/build/pdfmake';
import * as pdfFonts from 'pdfmake/build/vfs_fonts';
import { UserProfile } from '../models/user.model';

// Configure pdfMake fonts
(pdfMake as any).vfs = pdfFonts.pdfMake.vfs;

@Injectable({
  providedIn: 'root'
})
export class PdfGeneratorService {

  constructor() { }

  /**
   * Génère une attestation employeur au format PDF
   */
  generateAttestationEmployeur(userProfile: UserProfile): void {
    const currentDate = new Date().toLocaleDateString('fr-FR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    });

    const docDefinition: any = {
      pageSize: 'A4',
      pageMargins: [60, 80, 60, 80],
      content: [
        // Logo et en-tête
        {
          columns: [
            {
              image: this.getLogoBase64(),
              width: 120,
              alignment: 'left'
            },
            {
              text: '',
              width: '*'
            }
          ],
          margin: [0, 0, 0, 40]
        },

        // Titre ATTESTATION
        {
          text: 'ATTESTATION',
          style: 'title',
          alignment: 'center',
          margin: [0, 0, 0, 30]
        },

        // Corps de l'attestation
        {
          text: [
            'Nous soussignés, certifions au nom de ',
            { text: 'C.R.C.A.M. BRIE PICARDIE', bold: true },
            ', dont le siège est situé au\n',
            { text: '500 RUE SAINT FUSCIEN 80000 AMIENS', bold: true },
            ', que :'
          ],
          style: 'body',
          margin: [0, 0, 0, 20]
        },

        // Informations employé
        {
          text: [
            'Est employé dans notre organisme sous contrat :\n',
            `Depuis le : ${userProfile.dateEmbauche || '_________________'}\n\n`,
            `Occupe actuellement les fonctions de : ${userProfile.poste || '_________________'}\n\n`,
            `L'adresse de son lieu de travail habituel est : ${userProfile.lieuTravail || '_________________'}`
          ],
          style: 'body',
          margin: [0, 0, 0, 20]
        },

        // Note de validité
        {
          text: 'Les informations communiquées dans cette attestation ne sont valables qu\'à la date de son établissement.',
          style: 'body',
          margin: [0, 0, 0, 10]
        },

        {
          text: 'La présente attestation est délivrée pour servir et valoir ce que de droit.',
          style: 'body',
          margin: [0, 0, 0, 40]
        },

        // Date et lieu
        {
          text: `Fait à Amiens, le ${currentDate}`,
          alignment: 'right',
          style: 'body',
          margin: [0, 0, 0, 60]
        },

        // Signature
        {
          columns: [
            { text: '', width: '*' },
            {
              stack: [
                {
                  text: 'Responsable Relations Sociales et Paie et Contrats',
                  alignment: 'center',
                  style: 'signature'
                },
                {
                  text: 'Vincent MOREAU',
                  alignment: 'center',
                  bold: true,
                  margin: [0, 5, 0, 20]
                },
                {
                  // Espace pour signature manuscrite
                  text: '',
                  margin: [0, 0, 0, 40]
                }
              ],
              width: 250
            }
          ]
        },

        // Footer avec logo CA
        {
          image: this.getCreditAgricoleLogoBase64(),
          width: 150,
          alignment: 'right',
          margin: [0, 20, 0, 0]
        }
      ],
      footer: (currentPage: number, pageCount: number) => {
        return {
          columns: [
            {
              text: [
                { text: 'CAISSE RÉGIONALE DE CRÉDIT AGRICOLE MUTUEL BRIE PICARDIE\n', bold: true, fontSize: 8 },
                { text: 'Société coopérative à capital variable agréée en tant qu\'établissement de crédit. Société de courtage d\'assurances.\n', fontSize: 6 },
                { text: 'Siège social : 500 rue Saint-Fuscien 80095 AMIENS CEDEX 3 – Service Clients : N° CRISTAL 09 988 123 968 (appel non surtaxé)\n', fontSize: 6 },
                { text: 'N° 487 625 436 RCS Amiens – Immatriculée au registre des Intermédiaires en Assurances sous le N° 07 022 607. SWIFT : AGRIFRPP827 –\n', fontSize: 6 },
                { text: 'Site Internet : www.ca-briepicardie.fr (non sélén opérateuré).', fontSize: 6 }
              ],
              alignment: 'left',
              margin: [60, 0, 60, 20]
            }
          ]
        };
      },
      styles: {
        title: {
          fontSize: 16,
          bold: true,
          decoration: 'underline'
        },
        body: {
          fontSize: 11,
          lineHeight: 1.5
        },
        signature: {
          fontSize: 10
        }
      },
      defaultStyle: {
        font: 'Roboto'
      }
    };

    // Générer et télécharger le PDF
    pdfMake.createPdf(docDefinition).download(
      `attestation_employeur_${userProfile.matricule}_${Date.now()}.pdf`
    );
  }

  /**
   * Génère une attestation mutuelle au format PDF
   */
  generateAttestationMutuelle(userProfile: UserProfile): void {
    const currentDate = new Date().toLocaleDateString('fr-FR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    });

    const docDefinition: any = {
      pageSize: 'A4',
      pageMargins: [60, 80, 60, 80],
      content: [
        // Logo et en-tête
        {
          columns: [
            {
              image: this.getLogoBase64(),
              width: 120,
              alignment: 'left'
            },
            {
              text: '',
              width: '*'
            }
          ],
          margin: [0, 0, 0, 40]
        },

        // Titre ATTESTATION
        {
          text: 'ATTESTATION',
          style: 'title',
          alignment: 'center',
          margin: [0, 0, 0, 30]
        },

        // Corps de l'attestation
        {
          text: [
            'Nous soussignés, certifions au nom de ',
            { text: 'C.R.C.A.M. BRIE PICARDIE', bold: true },
            ', dont le siège est situé au ',
            { text: '500\nRUE SAINT FUSCIEN 80000 AMIENS', bold: true },
            ', que :\n\n'
          ],
          style: 'body',
          margin: [0, 0, 0, 20]
        },

        // Informations sur la mutuelle
        {
          text: 'employé(e) dans les services de ladite Caisse Régionale, ne cotise pas à l\'assurance complémentaire La Mutuelle Verte.',
          style: 'body',
          margin: [0, 0, 0, 20]
        },

        // Note de validité
        {
          text: 'Les informations communiquées dans cette attestation ne sont valables qu\'à la date de son établissement.',
          style: 'body',
          margin: [0, 0, 0, 10]
        },

        {
          text: 'La présente attestation est délivrée pour servir et valoir ce que de droit.',
          style: 'body',
          margin: [0, 0, 0, 40]
        },

        // Date et lieu
        {
          text: `Fait à Amiens, le ${currentDate}`,
          alignment: 'right',
          style: 'body',
          margin: [0, 0, 0, 60]
        },

        // Signature
        {
          columns: [
            { text: '', width: '*' },
            {
              stack: [
                {
                  text: 'Responsable Relations Sociales et Paie et Contrats',
                  alignment: 'center',
                  style: 'signature'
                },
                {
                  text: 'Vincent MOREAU',
                  alignment: 'center',
                  bold: true,
                  margin: [0, 5, 0, 20]
                },
                {
                  // Espace pour signature manuscrite
                  text: '',
                  margin: [0, 0, 0, 40]
                }
              ],
              width: 250
            }
          ]
        },

        // Footer avec logo CA
        {
          image: this.getCreditAgricoleLogoBase64(),
          width: 150,
          alignment: 'right',
          margin: [0, 20, 0, 0]
        }
      ],
      footer: (currentPage: number, pageCount: number) => {
        return {
          columns: [
            {
              text: [
                { text: 'CAISSE RÉGIONALE DE CRÉDIT AGRICOLE MUTUEL BRIE PICARDIE\n', bold: true, fontSize: 8 },
                { text: 'Société coopérative à capital variable agréée en tant qu\'établissement de crédit. Société de courtage d\'assurances.\n', fontSize: 6 },
                { text: 'Siège social : 500 rue Saint-Fuscien 80095 AMIENS CEDEX 3 – Service Clients : N° CRISTAL 09 988 123 968 (appel non surtaxé)\n', fontSize: 6 },
                { text: 'N° 487 625 436 RCS Amiens – Immatriculée au registre des Intermédiaires en Assurances sous le N° 07 022 607. SWIFT : AGRIFRPP827 –\n', fontSize: 6 },
                { text: 'Site Internet : www.ca-briepicardie.fr (non sélén opérateuré).', fontSize: 6 }
              ],
              alignment: 'left',
              margin: [60, 0, 60, 20]
            }
          ]
        };
      },
      styles: {
        title: {
          fontSize: 16,
          bold: true,
          decoration: 'underline'
        },
        body: {
          fontSize: 11,
          lineHeight: 1.5
        },
        signature: {
          fontSize: 10
        }
      },
      defaultStyle: {
        font: 'Roboto'
      }
    };

    pdfMake.createPdf(docDefinition).download(
      `attestation_mutuelle_${userProfile.matricule}_${Date.now()}.pdf`
    );
  }

  /**
   * Logo Brie Picardie en Base64
   * TODO: Remplacer par le vrai logo
   */
  private getLogoBase64(): string {
    // Placeholder - à remplacer par le vrai logo en base64
    return 'data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==';
  }

  /**
   * Logo Crédit Agricole en Base64
   * TODO: Remplacer par le vrai logo
   */
  private getCreditAgricoleLogoBase64(): string {
    // Placeholder - à remplacer par le vrai logo en base64
    return 'data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==';
  }
}
