# AdminLte.Net - Plataforma MultiTenant (Hexagonal)

Estrutura inicial de uma plataforma SaaS multiempresa com backend em .NET 10 (esqueleto) e frontend baseado em AdminLTE + React.

## Stack proposta
- Backend: ASP.NET Core 10 (arquitetura hexagonal)
- Frontend: React + Vite + AdminLTE
- Tempo real: SignalR
- Auth: JWT + Login social Google
- Multi-tenancy: por empresa (tenant)
- RBAC: Root, Admin, Supervisor e Usuário
- Email: SMTP configurado por empresa
- Files: abstração por hash com providers local/azure/aws

## Estrutura
- `src/backend`: solução backend com projetos por camada hexagonal.
- `src/frontend/adminlte-app`: app web inicial baseada em componentes.
- `docs/`: decisões de arquitetura e roadmap.

## Observações
Este repositório foi preparado como fundação. A persistência (EF Core), criptografia de segredo, trilhas de auditoria e integrações cloud devem ser conectadas na sequência.
