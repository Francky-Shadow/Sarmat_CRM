# Contexte système (C4 — Niveau 1)

```mermaid
C4Context
  title Contexte système — Sarmat CRM Intelligence

  Person(commercial, "Commercial / Manager", "Utilise le CRM via clients API ou futures apps")
  Person(adminHost, "Administrateur plateforme", "Gère tenants et configuration host")
  Person(integrateur, "Intégrateur partenaire", "Connecte systèmes tiers via API")

  System(crm, "Sarmat CRM", "API CRM multi-tenant, domaine ventes & IA planifiée")

  System_Ext(oauthClient, "Clients OAuth", "Apps mobiles, portails, scripts")
  System_Ext(payment, "Passerelle paiement", "Mobile money / carte — planifié")
  System_Ext(llm, "Fournisseurs LLM", "OpenAI-compatible, etc. — planifié")
  System_Ext(email, "Email / SMS", "Notifications — planifié")

  Rel(commercial, oauthClient, "Utilise")
  Rel(integrateur, oauthClient, "Développe")
  Rel(oauthClient, crm, "HTTPS / OIDC / REST")
  Rel(adminHost, crm, "Administration host & tenants")
  Rel(crm, payment, "Facturation — planifié")
  Rel(crm, llm, "Inférence IA — planifié")
  Rel(crm, email, "Notifications — planifié")
```

## Acteurs externes

| Acteur | Interaction | Phase |
|--------|-------------|-------|
| Commercial | CRUD métier via API | 2+ |
| Admin tenant | Users, rôles | 1 |
| Admin host | Tenants | 1 |
| Système de paiement | Webhooks abonnement | 6+ |
| Fournisseur IA | API HTTPS sortante | 5+ |

## Systèmes Sarmat hors périmètre technique

- **Sarmat.Nexus.Solution** : présent ailleurs sur poste dev, stack non ABP — pas d’intégration codée.
- Talentia, Choralia, Insights : non accessibles — non représentés sur le diagramme.