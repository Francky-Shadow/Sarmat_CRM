# Gestion des incidents

## Sévérités

| Niveau | Description | Exemple | Délai réponse cible |
|--------|-------------|---------|---------------------|
| **P1** | Service indisponible multi-tenant | API 5xx total, DB down | 15 min |
| **P2** | Fonction majeure dégradée | Auth intermitent, latence extrême | 1 h |
| **P3** | Impact limité | Bug UI Swagger, un tenant | Jour ouvré |
| **P4** | Cosmétique / doc | | Backlog |

## Processus

```mermaid
flowchart TD
  Detect[Détection alerte/client] --> Triage[Tri sévérité]
  Triage --> Comm[Communication statut]
  Comm --> Mitigate[Mitigation]
  Mitigate --> Resolve[Résolution]
  Resolve --> PIR[Post-incident review]
```

## Communication

- Tenants Enterprise : email statut sous 1 h (P1)
- Canal interne : chat équipe + ticket

## Playbooks rapides

### P1 — PostgreSQL inaccessible

1. Vérifier processus / conteneur PG
2. Espace disque
3. Restaurer dernière sauvegarde si corruption (avec validation prod)

### P1 — Boucle redémarrage host

1. Logs container/Kestrel
2. Rollback image précédente
3. Vérifier migration récente

### Sécurité — suspicion fuite tenant

1. Isoler instance si nécessaire
2. Activer logs audit renforcés
3. Notifier DPO / management
4. Analyse `AbpAuditLogs` + correctif hotfix

## Post-incident

- Document dans `KNOWN_ISSUES.md` ou ticket
- Actions préventives dans `TECHNICAL_DEBT.md`
- Mise à jour STRIDE si nouvelle menace