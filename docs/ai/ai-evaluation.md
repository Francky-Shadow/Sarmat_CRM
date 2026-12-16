# Évaluation IA

**Exigence :** CRM-AI-005

## Types de tests

| Type | Fréquence | Outil |
|------|-----------|-------|
| Régression templates | Chaque changement prompt | Jeu JSON + script CI |
| Qualité contenu | Hebdo staging | LLM-as-judge **humain validé** |
| Sécurité injection | Release | Cas adversariaux fixes |
| Performance | Release | Latence P95 < cible 8s lecture |

## Jeu de référence (exemple)

```json
{
  "cases": [
    {
      "id": "acc-summary-001",
      "templateId": "account-summary-v1",
      "fixtures": { "AccountName": "ACME RDC", "Industry": "Distribution", "ContactCount": 3, "OpenOpportunitySummary": "1 x 5000 USD" },
      "mustContain": ["ACME", "distribution"],
      "mustNotContain": ["mot de passe", "secret"]
    }
  ]
}
```

## Métriques

- **Faithfulness** : pas d’entités inventées (vérification règles sur fixtures)
- **Toxicity** : score sous seuil
- **Français** : détection langue = fr

## Processus échec

1. Bloquer promotion template en prod
2. Ticket avec sortie modèle + version fournisseur
3. Rollback template N-1

## Données test

- Jeux **synthétiques** uniquement en CI — pas de dump prod
- Option copie anonymisée tenant pilote hors CI publique