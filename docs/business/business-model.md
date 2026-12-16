# Modèle économique

**Marché initial :** Kinshasa, RDC — extension Afrique francophone puis international.

## Segments clients

| Segment | Besoin | Canal |
|---------|--------|-------|
| PME commerce & services | CRM simple, mobile-friendly (via intégrateurs) | Direct, partenaires |
| Agences & intégrateurs | API white-label multi-tenant | Partenariat |
| Directions commerciales (50–200 users) | Pipeline + IA + gouvernance | Vente assistée |

## Offre (plans — cible)

Détail fonctionnel : `feature-matrix-by-plan.md`.

| Plan | Cible | Prix indicatif (à valider marché) |
|------|-------|-----------------------------------|
| **Starter** | 1–5 utilisateurs, CRM core | Freemium / faible mensuel CDF-USD |
| **Pro** | Équipe commerciale, IA limitée | Mensuel par utilisateur |
| **Enterprise** | Quotas IA élevés, SSO, SLA | Sur devis |

## Sources de revenus

1. **Abonnement SaaS** récurrent (plan + sièges).
2. **Add-ons** : stockage documents, tokens IA supplémentaires.
3. **Services** : mise en place, formation, intégration (one-shot).

## Structure de coûts (principale)

| Poste | Phase | Note |
|-------|-------|------|
| Hébergement VPS / cloud | 1+ | ADR-013 — déploiement initial VPS |
| PostgreSQL managé ou auto-hébergé | 1 | |
| IA (API externes) | 5+ | Gouvernance coût — `ai/ai-cost-management.md` |
| Stockage objets (MinIO/S3) | 4+ | ADR-010 |
| Support & succès client | 2+ | |

## Hypothèses clés

- LTV augmente avec la **rétention données** (migration coûteuse).
- Le différenciateur **IA gouvernée + francophonie** justifie premium vs tableurs.
- Partenariats télécom/fintech locaux pour **mobile money** (Phase 6–7).

## Risques business

- Sensibilité prix en CDF / taux de change
- Connectivité intermittente → besoin API légère et sync offline (frontend futur)
- Concurrence globale (HubSpot, etc.) — positionnement local + conformité données