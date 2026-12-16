# Conception orientée événements

## Principes

1. **Cohésion forte** dans l’agrégat — modifications via racine.
2. **Couplage faible** entre modules via **événements domaine** et **événements intégration**.
3. **At-least-once** acceptable avec handlers **idempotents** (clé métier).

## Bus ABP

| Mécanisme | Usage Phase | Package |
|-----------|-------------|---------|
| `ILocalEventBus` | Handlers in-process | Défaut Phase 1–2 |
| `IDistributedEventBus` | Cross-process, intégrations | RabbitMQ Phase 8 |
| `EntityCreatedEto` etc. | Patterns ABP | Selon besoin |

## Événements métier planifiés (exemples)

| Événement | Producteur | Consommateurs |
|-----------|------------|---------------|
| `AccountCreatedEto` | Crm.Core | Audit, Intelligence (index) |
| `LeadConvertedEto` | Crm.Sales | Activities, Analytics |
| `OpportunityStageChangedEto` | Crm.Sales | Notifications, IA scoring |
| `TenantQuotaExceededEto` | Crm.Billing | IA gateway, API throttle |
| `DocumentUploadedEto` | Crm.Core | RAG ingestion |

## Schéma flux (conversion lead)

```mermaid
sequenceDiagram
  participant API as Sales AppService
  participant DOM as Lead Aggregate
  participant BUS as Event Bus
  participant CORE as Core Handler
  API->>DOM: Convert()
  DOM->>BUS: Publish LeadConvertedEto
  BUS->>CORE: Create Account/Contact
  Note over CORE: Transaction séparée — saga simple ou outbox future
```

## Outbox (planifié)

- Phase 3–4 : table `OutgoingEvents` + dispatcher pour fiabilité RabbitMQ.
- Phase 1 : transactions EF locales suffisantes.

## Anti-patterns interdits

- Handler qui appelle directement un repository d’un autre module Domain.
- Événements géants avec graphe objet complet — préférer IDs + DTO légers.

## Référence

ADR-006 — Event-driven architecture.