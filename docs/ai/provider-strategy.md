# Stratégie fournisseurs IA

## Abstraction

Interface cible (conceptuelle) :

```csharp
public interface IAICompletionProvider
{
    Task<CompletionResult> CompleteAsync(CompletionRequest request, CancellationToken ct);
    Task<EmbeddingResult> EmbedAsync(EmbedRequest request, CancellationToken ct);
}
```

Enregistrement DI par **nom** (`OpenAI`, `AzureOpenAI`, `Anthropic`, `LocalOllama` expérimental).

## Critères de sélection

| Critère | Poids |
|---------|-------|
| Disponibilité depuis VPS cible (RDC / EU) | Haute |
| Coût token input/output | Haute |
| Qualité français | Haute |
| DPA / pas réentraînement données | Must |
| Latence P95 | Moyenne |

## Configuration par environnement

| Env | Fournisseur suggéré |
|-----|---------------------|
| Dev | Modèle économique cloud ou Ollama local |
| Staging | Même que prod, quotas réduits |
| Prod | Fournisseur principal + **fallback** lecture seule |

## Secrets

- Clés API en variables `CRM_AI__PROVIDERS__OPENAI__APIKEY`
- Rotation trimestrielle

## Embeddings

- Modèle embedding fixe par version index (re-index si changement)
- Dimension alignée colonne `vector(n)` — ADR-008

## Compliance

- Liste blanche URLs sortantes au firewall VPS
- Pas d’envoi données **Restreint** (mots de passe, tokens)

ADR-007 — AI provider abstraction.