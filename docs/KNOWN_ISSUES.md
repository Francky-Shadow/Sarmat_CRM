# Problèmes connus

1. **Docker Desktop arrêté** lors de la livraison → compose non démarré sur la machine agent ; fichiers prêts.
2. **Proxy Access Bank (407)** peut bloquer `abp` / NuGet ; utiliser `NO_PROXY=*` ou feed local.
3. **Execution Policy** a bloqué `initialize-solution.ps1` à la création ABP (non bloquant ensuite).
4. Pages Account LeptonX Lite présentes (nécessaires OpenIddict) — ce n’est **pas** un frontend CRM métier.
5. Health probes localhost depuis PowerShell agent : éviter (politique Defender) ; vérifier via navigateur.
