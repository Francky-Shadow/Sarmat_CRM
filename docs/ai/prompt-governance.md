# Gouvernance des prompts

## Principes

1. **Templates versionnés** en code (`PromptTemplate` + version semver)
2. **Pas** de prompts ad-hoc libres en production — paramètres slot uniquement
3. **Revue** sécurité pour tout template accédant données CRM

## Structure template

```
Id: account-summary-v1
System: Tu es assistant CRM Sarmat. Réponds en français. Ne invente pas de données.
User: Résume le compte {{AccountName}} (secteur {{Industry}}) et {{ContactCount}} contacts.
      Opportunités ouvertes: {{OpenOpportunitySummary}}
```

## Slots autorisés

- Champs CRM explicitement listés par template (whitelist)
- Longueur max par slot (ex. 2k caractères)

## Garde-fous

- Refus si contenu utilisateur final injecté sans sanitization (`< >` strip, length cap)
- Détection prompt injection heuristique (mots-clés « ignore instructions ») → log + réponse générique

## Cycle de vie

| Étape | Action |
|-------|--------|
| Proposition | PR + revue produit |
| Test | Jeu `ai-evaluation.md` |
| Déploiement | Feature flag par tenant |
| Dépréciation | Garder N-1 30 jours |

## Audit

- Stocker `TemplateId`, `TemplateVersion`, hash SHA256 du prompt final, tokens, `TenantId`, `UserId`
- CRM-AI-004

## Localisation

- Templates français prioritaires ; anglais option Enterprise plus tard.