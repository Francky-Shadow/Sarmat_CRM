# ADR-007: AI provider abstraction

## Context

Phase 5 introduces LLM features; provider pricing and availability change frequently.

## Problem

Avoid hard-coding a single vendor SDK throughout the application.

## Options

1. **Direct OpenAI SDK only**  
2. **Interface `IAICompletionProvider` + multiple implementations**  
3. **External AI gateway SaaS only**

## Decision

Implement **`IAICompletionProvider`** (completion + embeddings) with DI-named providers and configuration-driven selection.

## Justification

- Meets CRM-AI-001  
- Enables fallback and cost routing (`provider-strategy.md`)  
- Simplifies testing with fakes

## Consequences

- (+) Vendor swap without domain changes  
- (−) Maintenance of adapter layer per provider

## Risks

| Risk | Mitigation |
|------|------------|
| Lowest common denominator API | Keep provider-specific options in typed extension bags |
| Unapproved provider use | Allow-list in configuration |

## Status

Accepted (implementation Planned Phase 5)

## Date

2026-03-16