# Arquitetura proposta

## Hexagonal (Ports & Adapters)
- **Domain**: regras centrais (empresa, usuários, papéis, notificações, catálogo, arquivos).
- **Application**: casos de uso e contratos de saída (`IEmailSender`, `IFileStorageProvider`, etc.).
- **Infrastructure**: adapters externos (SMTP, storage providers, tenant middleware).
- **Api**: entrada HTTP/SignalR e políticas de autenticação/autorização.

## Multi-tenant
- Tenant resolvido por `X-Tenant-Id` (ou query) e guardado em contexto.
- Root pode operar sem restrição de tenant para operações globais.
- Usuários não-root sempre particionados por tenant no repositório.

## Segurança (boas práticas)
1. JWT com `issuer`, `audience`, rotação de chaves e expiração curta.
2. Segredos SMTP por tenant cifrados em repouso (ex.: Key Vault/KMS + envelope encryption).
3. Política RBAC + claims de permissão finas.
4. Auditoria para criação/edição/exclusão e disparo de notificações.
5. Hardening de API: rate-limit, anti-brute-force, validação de input e idempotência.
6. Logs estruturados com correlação (`tenantId`, `userId`, `traceId`).

## Funcionalidades cobertas no esqueleto
- Roles: Root, TenantAdmin, TenantSupervisor, TenantUser.
- Notificações com marcar como lida/excluir.
- Broadcast de notificações para usuários.
- Catálogo de produtos/serviços por grupo.
- Empresa com plano, configurações e histórico de pagamento.
- SMTP por empresa.
- Storage por hash com providers local/azure/aws.
