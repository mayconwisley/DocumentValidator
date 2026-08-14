# Document Validator

<img src="src/DocumentValidator.Wpf/Assets/Branding/document-validator-logo-dark-transparent.png" alt="Document Validator" width="420" />

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-Windows-0078D6?logo=windows&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10-512BD4?logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white)
![MVVM](https://img.shields.io/badge/MVVM-CommunityToolkit-0F6CBD)

Aplicação desktop WPF para Windows que valida conjuntos de documentos PDF organizados em subpastas. A identificação acontece pelo código cadastrado no nome do arquivo; modelos, resultados e documentos permanecem no computador do usuário.

> Consulte o [Manual de uso](docs/MANUAL-DE-USO.md) para o passo a passo completo.

Logos e ícones para os temas claro e escuro estão em [`src/DocumentValidator.Wpf/Assets/Branding`](src/DocumentValidator.Wpf/Assets/Branding).

## Recursos

- Catálogo local de modelos documentais em SQLite;
- identificação de documentos pelo código presente no nome do PDF;
- verificação de documentos obrigatórios, ocorrências esperadas e arquivos não reconhecidos;
- leitura de páginas e validação opcional de assinatura textual;
- detecção e comparação complementar de PDF mesclado;
- análise assíncrona, com progresso e cancelamento;
- temas claro e escuro;
- exportação de resultados em CSV UTF-8 com BOM.

## Requisitos

- Windows 10 ou superior;
- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) para executar pelo código-fonte;
- acesso de leitura às pastas de documentos que serão analisadas.

## Execução local

```powershell
dotnet run --project src/DocumentValidator.Wpf/DocumentValidator.Wpf.csproj
```

Na primeira execução, a aplicação cria e migra automaticamente o banco SQLite em `data/document-validator.db`, ao lado do executável. Cadastre os modelos documentais antes de iniciar a análise.

## Verificação

```powershell
dotnet test DocumentValidator.sln
```

## Estrutura da solução

```text
src/
├── DocumentValidator.Domain/          # Regras e tipos do domínio
├── DocumentValidator.Application/     # Casos de uso e contratos
├── DocumentValidator.Infrastructure/  # SQLite, filesystem, PDF e CSV
└── DocumentValidator.Wpf/             # Interface WPF/MVVM
tests/
├── DocumentValidator.Domain.Tests/
└── DocumentValidator.Application.Tests/
```

## Privacidade

O processamento é local. PDFs e conteúdo extraído não são enviados a serviços de nuvem, APIs externas ou mecanismos de OCR online.
