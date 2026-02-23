# Roadmap de implementação

1. **Persistência e migrações**
   - EF Core com `DbContext` tenant-aware.
   - índices por `(TenantId, Id)`.
2. **Identidade e autenticação**
   - ASP.NET Identity com custom user + external login Google.
   - refresh token seguro e revogação.
3. **RBAC avançado**
   - matriz de permissões por módulo/ação.
   - toggle de "usuário pode alterar permissões".
4. **Notificações robustas**
   - caixa de entrada paginada.
   - SignalR + fallback por email.
5. **Módulo financeiro da empresa**
   - assinatura/plano, histórico de faturas e estado do tenant.
6. **Arquivos**
   - deduplicação por hash, antivírus, URL assinada e lifecycle policy.
