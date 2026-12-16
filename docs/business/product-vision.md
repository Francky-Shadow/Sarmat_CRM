# Vision produit — Sarmat CRM Intelligence

**Signature :** *Know your customers. Grow your business.*  
**Version :** 0.1 (Phase 0) — 2026-03-16

## Énoncé de vision

Offrir aux PME et équipes commerciales d’Afrique francophone — en commençant par **Kinshasa (RDC)** — un CRM **API-first**, intelligent et abordable, qui centralise la relation client, accélère le cycle de vente et propose des recommandations IA **explicables et gouvernées**, sans dépendre d’une suite propriétaire fermée.

## Problèmes adressés

1. **Dispersion des données** : fichiers Excel, WhatsApp, carnets papier — pas de vue client unique.
2. **Suivi commercial faible** : leads perdus, relances oubliées, pipeline invisible.
3. **Outils occidentaux mal adaptés** : coût USD, connectivité, francophonie, mobile money (phases ultérieures).
4. **IA non maîtrisée** : risque de fuite de données et coûts opaques sans gouvernance.

## Proposition de valeur

| Pilier | Description |
|--------|-------------|
| **Connaissance client** | Fiche compte/contact, historique d’interactions (phases 2–4) |
| **Croissance** | Pipeline ventes, prévisions, activités (phases 3–4) |
| **Intelligence** | Assistant contextuel, scoring, synthèses — avec quotas et traçabilité (phase 5+) |
| **Plateforme** | Multi-tenant SaaS, API ouverte pour intégrateurs et futurs frontends |

## Principes directeurs

- **Backend-first** : la vérité métier vit dans l’API et le domaine DDD.
- **Monolithe modulaire** : un déploiement, des frontières de modules claires (évolution possible vers services).
- **Open Source ABP** : pas de dépendance licence commerciale pour l’OSS de base.
- **Confiance** : isolation tenant, chiffrement, conformité progressive (RGPD-like).

## Non-objectifs Phase 0–1

- Application mobile native complète
- ERP / comptabilité générale
- Copie d’autres produits Sarmat (Nexus, etc.) sans cadrage

## Indicateurs de succès (north star — cibles futures)

- Taux d’adoption active hebdomadaire par tenant
- Conversion lead → opportunité gagnée
- Temps moyen de réponse commercial
- Coût IA / tenant sous quota défini (voir `docs/ai/ai-cost-management.md`)