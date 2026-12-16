# Checklist sécurité

## Avant chaque release

- [ ] Aucun secret commité (scan repo)
- [ ] Migrations revues (pas de DROP destructif non planifié)
- [ ] Endpoints métier avec `[Authorize]` + permissions
- [ ] Tests isolation tenant (quand métier existe)
- [ ] Swagger désactivé ou protégé en prod (décision prod)
- [ ] Certificat OpenIddict prod valide et renouvellement calendrier
- [ ] Compte PostgreSQL moindre privilège (pas superuser app)
- [ ] Sauvegarde PG testée (`backup-restore.md`)

## Nouveau module métier

- [ ] DTOs sans champs internes sensibles exposés
- [ ] Validation entrées (FluentValidation ou data annotations)
- [ ] Pas de concatenation SQL brute
- [ ] Rate limiting endpoints coûteux (IA, export)

## IA (Phase 5+)

- [ ] Quota vérifié avant appel fournisseur
- [ ] Journal audit sans PII brute
- [ ] Liste fournisseurs approuvés (`provider-strategy.md`)

## Incident

Suivre `operations/incident-management.md`.