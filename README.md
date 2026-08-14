# Validador de Documentos PDF

Aplicação desktop WPF (.NET 10) para validar lotes de PDFs por pasta. O catálogo de modelos é local, persistido em SQLite, e nenhum documento é enviado para serviços externos.

## Execução

```powershell
dotnet run --project src/DocumentValidator.Wpf/DocumentValidator.Wpf.csproj
```

Na primeira inicialização, o banco é criado e migrado automaticamente em `data/document-validator.db` junto ao executável. Cadastre os modelos antes de iniciar uma análise.

## Verificação

```powershell
dotnet test DocumentValidator.sln
```
