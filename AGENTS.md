# AGENTS.md — Validador de Documentos PDF

## 1. Objetivo

Criar uma aplicação desktop Windows simples, usando **C# + .NET 10 + WPF**, para validar conjuntos de documentos PDF armazenados em pastas de colaboradores/processos.

A aplicação deve permitir:

- cadastrar os modelos de documentos utilizados naquela instalação;
- selecionar uma pasta raiz;
- localizar as subpastas existentes;
- analisar os PDFs individuais de cada subpasta;
- identificar cada documento pelo código do modelo presente no nome do arquivo;
- detectar documentos obrigatórios ausentes;
- detectar documentos duplicados;
- identificar PDFs não reconhecidos;
- localizar, quando existir, o PDF mesclado;
- validar o PDF mesclado de forma complementar;
- mostrar os resultados em uma interface WPF;
- exportar os resultados para CSV.

O projeto deve permanecer pequeno, organizado, testável e fácil de manter.

Não criar abstrações ou padrões sem necessidade concreta.

---

# 2. Stack obrigatória

Usar:

- C#;
- .NET 10;
- WPF;
- MVVM;
- SQLite;
- Entity Framework Core;
- Microsoft.Extensions.DependencyInjection;
- Microsoft.Extensions.Logging;
- nullable reference types;
- async/await;
- CancellationToken.

Pode usar:

- CommunityToolkit.Mvvm;
- CsvHelper para exportação CSV;
- uma biblioteca PDF compatível com .NET moderno para leitura de páginas e extração textual.

A biblioteca PDF deve ficar isolada na Infrastructure.

---

# 3. Escopo funcional

A aplicação trabalha com uma pasta raiz.

Exemplo:

```text
C:\Admissoes\
├── 115621_Jhonatan\
│   ├── FPDO100_115621.pdf
│   ├── FPDO102_115621.pdf
│   ├── HRDO100_115621.pdf
│   ├── HRDO103_115621.pdf
│   └── ADMISSAO_115621.pdf
│
├── 115622_Maria\
│   ├── FPDO100_115622.pdf
│   ├── FPDO102_115622.pdf
│   ├── HRDO100_115622.pdf
│   └── ADMISSAO_115622.pdf
│
└── ...
```

Cada subpasta representa um colaborador, matrícula, processo ou conjunto documental.

Não assumir que o nome da subpasta possui formato fixo.

---

# 4. Regra principal de identificação

A identificação oficial de um documento deve ser feita pelo **código de modelo presente no nome do arquivo**.

Exemplos:

```text
FPDO100 → Contrato de Trabalho
FPDO102 → Recebimento de Crachá
HRDO100 → Jornada de Trabalho
```

Esses códigos NÃO podem ficar fixos no código-fonte.

Cada instalação da aplicação pertence a um único cliente.

Os modelos desse cliente devem ser cadastrados localmente e persistidos no SQLite.

Não deve existir entidade, tabela ou tela de cliente.

---

# 5. Prioridade das validações

Usar a seguinte ordem:

```text
1. Código do modelo no nome do arquivo
2. Presença do modelo obrigatório
3. Quantidade de ocorrências
4. Quantidade de páginas
5. Conteúdo textual, quando configurado
6. Comparação complementar com PDF mesclado
```

Não usar conteúdo textual como forma primária de identificação quando o código do modelo está disponível.

---

# 6. Modelos documentais

A própria instalação possui seu catálogo local de modelos.

Modelo sugerido:

```csharp
public sealed class DocumentModel
{
    public Guid Id { get; private set; }

    public string Code { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public bool IsRequired { get; private set; }

    public int ExpectedOccurrences { get; private set; }

    public string? ContentSignature { get; private set; }

    public bool IsActive { get; private set; }
}
```

Regras:

- `Code` obrigatório;
- `Name` obrigatório;
- `ExpectedOccurrences >= 1`;
- `ContentSignature` opcional;
- modelo pode ser desativado;
- código deve ser único na instalação.

Criar unique index:

```text
code
```

Como cada cliente terá seu próprio `.exe` e seu próprio banco SQLite, não é necessário escopo por cliente.

---

# 7. Persistência

Usar SQLite + EF Core.

Não usar banco externo.

Arquivo sugerido:

```text
data/document-validator.db
```

O caminho deve ser criado automaticamente quando necessário.

Usar migrations do EF Core.

Tabela mínima:

```text
document_models
```

Não criar tabelas de histórico de processamento na primeira versão.

---

# 8. Convenção do banco

Usar nomes em `snake_case`.

Exemplo:

```text
document_models
---------------
id
code
name
is_required
expected_occurrences
content_signature
is_active
```


---

# 9. Arquitetura

Usar organização mínima inspirada em Clean Architecture.

Solution:

```text
DocumentValidator.sln
```

Projetos:

```text
src/
├── DocumentValidator.Domain/
├── DocumentValidator.Application/
├── DocumentValidator.Infrastructure/
└── DocumentValidator.Wpf/

tests/
├── DocumentValidator.Domain.Tests/
└── DocumentValidator.Application.Tests/
```

Não criar outros projetos sem necessidade real.

---

# 10. Dependências entre projetos

Permitir:

```text
Domain
↑
Application
↑
Infrastructure
↑
WPF
```

Mais precisamente:

```text
Application → Domain
Infrastructure → Application + Domain
WPF → Application + Infrastructure
```

O Domain não referencia nenhum outro projeto.

O Application não referencia WPF ou Infrastructure.

---

# 11. Domain

O Domain deve conter apenas regras e conceitos da aplicação.

Estrutura sugerida:

```text
Domain/
├── DocumentModels/
│   └── DocumentModel.cs
│
└── Validation/
    ├── FolderValidationStatus.cs
    ├── DocumentValidationStatus.cs
    ├── ValidationIssueType.cs
    └── ValidationIssue.cs
```

Não colocar:

- EF Core;
- DbContext;
- WPF;
- filesystem;
- biblioteca PDF;
- logger;
- CSV.

---

# 12. Application

A Application orquestra os casos de uso.

Estrutura sugerida:

```text
Application/
├── Abstractions/
│   ├── Persistence/
│   │   └── IDocumentModelRepository.cs
│   │
│   ├── FileSystem/
│   │   └── IDirectoryScanner.cs
│   │
│   ├── Pdf/
│   │   └── IPdfDocumentReader.cs
│   │
│   └── Reports/
│       └── IValidationReportExporter.cs
│
├── DocumentModels/
│   ├── CreateDocumentModelUseCase.cs
│   ├── UpdateDocumentModelUseCase.cs
│   ├── GetDocumentModelsUseCase.cs
│   └── DeactivateDocumentModelUseCase.cs
│
└── Validation/
    ├── ValidateRootDirectoryUseCase.cs
    ├── ValidateFolderUseCase.cs
    ├── DocumentModelIdentifier.cs
    └── MergedPdfValidator.cs
```

Não criar MediatR.

Use cases podem ser classes pequenas chamadas diretamente pelos ViewModels.

---

# 13. Repositórios

Como existe persistência configurável, usar repositório somente para os modelos documentais.

```csharp
public interface IDocumentModelRepository
{
    Task<IReadOnlyList<DocumentModel>> GetAllActiveAsync(
        CancellationToken cancellationToken);

    Task<DocumentModel?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken);

    Task AddAsync(
        DocumentModel model,
        CancellationToken cancellationToken);
}
```

Não criar repositório genérico.

Não criar `IGenericRepository<T>`.

---

# 14. Unit of Work

Não criar `IUnitOfWork` customizado.

O `DbContext` do EF Core já oferece a unidade transacional necessária.

Nos use cases de escrita, persistir com:

```csharp
await dbContext.SaveChangesAsync(cancellationToken);
```

Se for necessário desacoplar isso da Application, usar uma abstração simples como:

```csharp
public interface IApplicationDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
```

Evitar criar uma abstração maior do que o necessário.

---

# 15. Infrastructure

Estrutura sugerida:

```text
Infrastructure/
├── Persistence/
│   ├── DocumentValidatorDbContext.cs
│   ├── Configurations/
│   │   └── DocumentModelConfiguration.cs
│   ├── Repositories/
│   │   └── DocumentModelRepository.cs
│   └── Migrations/
│
├── FileSystem/
│   └── DirectoryScanner.cs
│
├── Pdf/
│   └── PdfDocumentReader.cs
│
└── Reports/
    └── CsvValidationReportExporter.cs
```

---

# 16. WPF

Usar MVVM.

Estrutura sugerida:

```text
Wpf/
├── Views/
│   ├── MainWindow.xaml
│   └── DocumentModelsView.xaml
│
├── ViewModels/
│   ├── MainViewModel.cs
│   ├── DocumentModelsViewModel.cs
│   ├── FolderValidationItemViewModel.cs
│   └── DocumentValidationItemViewModel.cs
│
├── Services/
│   ├── FolderPickerService.cs
│   └── DialogService.cs
│
├── App.xaml
└── App.xaml.cs
```

Pode usar CommunityToolkit.Mvvm.

Não colocar regra de negócio na View.

Não colocar acesso ao banco diretamente no ViewModel.

Não acessar DbContext diretamente na interface.

---

# 17. Tela principal

A tela principal deve possuir:

```text
Pasta raiz:
[ C:\Admissoes                               ] [Selecionar]

[Analisar] [Cancelar] [Exportar CSV]
```

Resumo:

```text
Pastas analisadas
Completas
Incompletas
Divergentes
Erros
Tempo total
```

Grid principal:

```text
Pasta
Quantidade de PDFs
Modelos encontrados
Ausentes
Duplicados
Não reconhecidos
PDF mesclado
Páginas individuais
Páginas mesclado
Status
```

---

# 18. Tela de modelos

Campos:

```text
Código
Nome
Obrigatório
Ocorrências esperadas
Assinatura de conteúdo
Ativo
```

Exemplo:

```text
FPDO100
Contrato de Trabalho
Obrigatório: Sim
Ocorrências: 1
Assinatura: CONTRATO DE TRABALHO A TÍTULO DE EXPERIÊNCIA
```

`ContentSignature` deve ser opcional.

---

# 20. Identificação do código do modelo

Não depender de `Contains` espalhado pelo código.

Criar uma única classe responsável por extrair o código.

Exemplo:

```csharp
public sealed class DocumentModelIdentifier
{
    public string? Identify(
        string fileName,
        IReadOnlyDictionary<string, DocumentModel> models)
    {
        var name = Path.GetFileNameWithoutExtension(fileName);

        foreach (var code in models.Keys)
        {
            if (name.Contains(
                code,
                StringComparison.OrdinalIgnoreCase))
            {
                return code;
            }
        }

        return null;
    }
}
```

Se o padrão real de nomes permitir uma extração determinística melhor, preferir essa abordagem.

Não adicionar regex genérica sem saber o padrão dos clientes.

O algoritmo deve usar os códigos cadastrados naquela instalação.

---

# 21. Catálogo em memória

Ao iniciar uma análise:

```text
SQLite
        ↓
Carrega todos os modelos ativos
        ↓
Dictionary<string, DocumentModel>
        ↓
Processamento das pastas
```

Criar:

```csharp
var modelsByCode = models.ToDictionary(
    x => x.Code,
    StringComparer.OrdinalIgnoreCase);
```

Não consultar SQLite para cada arquivo.

O banco deve ser acessado uma única vez para carregar o catálogo necessário para aquela execução.

---

# 22. Scanner de diretórios

O scanner deve:

1. receber a pasta raiz;
2. localizar as subpastas;
3. localizar arquivos `.pdf`;
4. ignorar outros tipos;
5. não abrir os PDFs nessa etapa.

Produzir uma estrutura simples:

```csharp
public sealed record FolderScanResult(
    string FolderPath,
    IReadOnlyList<string> PdfFiles);
```

---

# 23. Primeira fase da análise

Primeiro analisar somente nomes de arquivos.

Fluxo:

```text
Pasta
 ↓
PDFs
 ↓
Extrai código
 ↓
Compara com catálogo
 ↓
Documentos presentes
Documentos ausentes
Duplicidades
Não reconhecidos
```

Essa etapa deve acontecer antes de abrir os PDFs.

Isso permite detectar rapidamente grande parte dos problemas.

---

# 24. Segunda fase da análise

Após a validação estrutural, abrir os PDFs quando necessário.

Extrair:

```text
Número de páginas
Texto por página, somente quando necessário
```

Não carregar PDF como imagem.

Não manter bytes de todos os arquivos em memória.

---

# 25. PDF mesclado

O PDF mesclado é uma validação complementar.

Não considerá-lo como fonte principal para determinar quais documentos deveriam existir.

Tentar identificá-lo usando uma combinação de:

- arquivo com maior quantidade de páginas;
- nome indicando admissão/mesclagem;
- presença de múltiplos documentos;
- presença de página de assinatura.

Se não for possível determinar com segurança:

```text
MergedPdfAmbiguous
```

Não escolher silenciosamente um arquivo errado.

---

# 26. Página de assinatura

A última página do documento assinado poderá possuir informações de assinatura digital.

Detectar por conteúdo, usando indicadores como:

```text
Este documento foi assinado com certificado digital
Identificação do processo
Verificador de autenticidade
Integridade do documento assinado
Assinaturas:
```

Essa página não deve contar como documento obrigatório.

Não assumir unicamente que toda última página deve ser descartada.

---

# 27. Quantidade de páginas

Para os documentos individuais:

```text
TotalIndividualPages =
    soma das páginas dos PDFs individuais
```

Para o mesclado:

```text
MergedDocumentPages =
    páginas do mesclado
    - páginas identificadas como assinatura
```

Comparar:

```text
TotalIndividualPages == MergedDocumentPages
```

Essa regra é apenas uma evidência de consistência.

Não deve ser a única validação.

---

# 28. Validação por conteúdo

Quando `ContentSignature` estiver configurado:

1. extrair texto;
2. normalizar;
3. procurar a assinatura configurada.

Exemplo:

```text
Modelo:
FPDO100

Assinatura:
CONTRATO DE TRABALHO A TÍTULO DE EXPERIÊNCIA
```

Se:

```text
Nome do arquivo indica FPDO100
```

mas o conteúdo não contém a assinatura esperada:

```text
ContentMismatch
```

A pasta deve ser marcada como divergente.

---

# 29. Normalização textual

Criar uma classe pequena:

```text
TextNormalizer
```

Ela deve:

- converter para uma forma consistente;
- remover espaços duplicados;
- normalizar quebras de linha;
- ignorar diferença de maiúsculas/minúsculas;
- normalizar Unicode quando necessário.

Não remover conteúdo indiscriminadamente.

---

# 30. Status

Status de pasta:

```csharp
public enum FolderValidationStatus
{
    Complete,
    Incomplete,
    Divergent,
    Error
}
```

Regras:

### Complete

Todos os obrigatórios encontrados e nenhuma divergência relevante.

### Incomplete

Um ou mais documentos obrigatórios ausentes.

### Divergent

Exemplos:

- duplicidade;
- documento não reconhecido;
- conteúdo incompatível;
- mesclado incompatível;
- quantidade de páginas inconsistente.

### Error

Falha técnica que impede validar aquela pasta.

---

# 31. Resultado por documento

Modelo sugerido:

```csharp
public sealed record DocumentValidationResult(
    string FilePath,
    string FileName,
    string? ModelCode,
    string? ModelName,
    int? PageCount,
    DocumentValidationStatus Status,
    string? Message);
```

---

# 32. Resultado por pasta

Modelo sugerido:

```csharp
public sealed record FolderValidationResult(
    string FolderPath,
    IReadOnlyList<DocumentValidationResult> Documents,
    IReadOnlyList<ValidationIssue> Issues,
    int IndividualPages,
    int? MergedPages,
    FolderValidationStatus Status);
```

Usar modelos imutáveis para resultados quando possível.

---

# 33. Processamento assíncrono

A UI não pode travar.

Usar:

```csharp
Task
async/await
CancellationToken
IProgress<T>
```

Botão cancelar deve cancelar a análise atual.

Não usar:

```csharp
.Result
.Wait()
Task.WaitAll()
```

na UI thread.

---

# 34. Paralelismo

Pode processar pastas em paralelo.

Usar concorrência limitada.

Exemplo:

```csharp
var options = new ParallelOptions
{
    MaxDegreeOfParallelism =
        Math.Max(2, Environment.ProcessorCount / 2),

    CancellationToken = cancellationToken
};
```

Não criar uma Task ilimitada para cada PDF.

Não paralelizar operações triviais de filesystem sem necessidade.

---

# 35. Erros

Falha em um PDF não deve cancelar o lote inteiro.

Exemplo:

```text
237 pastas
236 processadas
1 com PDF corrompido
```

Resultado:

```text
236 resultados normais
1 resultado Error
```

Não interromper toda a execução.

---

# 36. Logging

Usar logging estruturado.

Registrar:

- início da aplicação;
- início da análise;
- pasta raiz;
- quantidade de pastas;
- quantidade de PDFs;
- arquivos não reconhecidos;
- documentos ausentes;
- duplicidades;
- erros de leitura;
- cancelamento;
- duração total.

Não registrar conteúdo integral dos PDFs.

Não registrar dados pessoais desnecessários.

---

# 37. Privacidade

O sistema deve funcionar localmente.

Não enviar PDFs para:

- cloud;
- APIs externas;
- IA;
- serviços online de OCR;
- serviços externos de comparação.

Os documentos podem conter dados pessoais e trabalhistas.

---

# 38. CSV

Permitir exportação dos resultados.

Exemplo:

```csv
Pasta,Status,Ausentes,Duplicados,NaoReconhecidos,PaginasIndividuais,PaginasMesclado,Observacoes
115621_Jhonatan,Complete,,,0,9,9,
115622_Maria,Incomplete,HRDO103,,0,8,8,Documento obrigatório ausente
```

Usar UTF-8 com BOM.

Não depender do Excel instalado.

---

# 39. Result Pattern

Pode usar Result Pattern quando agregar clareza.

Não criar Result extremamente genérico ou complexo.

Exemplo aceitável:

```csharp
Result<T>
```

com:

```text
Success
Failure
Error
```

Usar para operações onde falha é esperada.

Não usar exceção para:

- documento ausente;
- documento duplicado;
- arquivo não reconhecido.

Esses são resultados de validação.

---

# 40. DI

Registrar dependências no startup da aplicação.

Exemplo conceitual:

```csharp
services.AddDbContext<DocumentValidatorDbContext>();

services.AddScoped<IDocumentModelRepository, DocumentModelRepository>();

services.AddTransient<ValidateRootDirectoryUseCase>();
services.AddTransient<ValidateFolderUseCase>();

services.AddSingleton<IDirectoryScanner, DirectoryScanner>();
services.AddSingleton<IPdfDocumentReader, PdfDocumentReader>();
```

Avaliar lifetimes corretamente.

Não registrar DbContext como singleton.

---

# 41. Inicialização do banco

Ao iniciar a aplicação:

1. garantir existência do diretório do banco;
2. criar/migrar o SQLite;
3. carregar configurações básicas.

Usar migrations.

Evitar `EnsureCreated()` se migrations forem utilizadas.

---

# 42. Testes

Priorizar testes de regras de negócio.

Criar testes para:

```text
DocumentModelIdentifier
TextNormalizer
ValidateFolderUseCase
MergedPdfValidator
```

Cenários obrigatórios:

- todos os documentos presentes;
- documento obrigatório ausente;
- documento opcional ausente;
- documento duplicado;
- arquivo não reconhecido;
- modelo desativado;
- conteúdo válido;
- conteúdo divergente;
- mesclado compatível;
- mesclado incompatível;
- página de assinatura ignorada;
- PDF inválido;
- cancelamento.

---

# 43. Ordem de implementação

## Fase 1 — Solution

- criar solution;
- criar projetos;
- configurar referências;
- configurar DI;
- criar WPF inicial.

## Fase 2 — Persistência

- DocumentModel;
- DbContext;
- configuration;
- migrations;
- CRUD de modelos.

## Fase 3 — Scanner

- selecionar pasta;
- localizar subpastas;
- localizar PDFs.

## Fase 4 — Classificação

- carregar catálogo em memória;
- identificar código pelo nome;
- detectar ausentes;
- detectar duplicados;
- detectar desconhecidos.

## Fase 5 — PDF

- quantidade de páginas;
- extração de texto;
- assinatura de conteúdo.

## Fase 6 — Mesclado

- detectar candidato;
- ignorar assinatura;
- comparar páginas;
- comparar documentos.

## Fase 7 — Interface

- resumo;
- DataGrid;
- detalhes;
- progresso;
- cancelamento.

## Fase 8 — Exportação

- CSV.

## Fase 9 — Testes

- cobrir regras principais.

---

# 44. O que não fazer

Não implementar:

- API;
- ASP.NET;
- PostgreSQL;
- SQL Server;
- autenticação;
- autorização;
- multi-tenant complexo;
- Repository genérico;
- Unit of Work customizado;
- MediatR;
- CQRS;
- Domain Events;
- Event Bus;
- microservices;
- AutoMapper sem necessidade;
- FluentValidation sem necessidade;
- OCR inicialmente;
- processamento em cloud;
- histórico permanente de análises;
- dashboards complexos.

---

# 45. Critérios de aceite

A primeira versão estará pronta quando:

- [ ] modelo documental puder ser cadastrado;
- [ ] código puder ser configurado localmente;
- [ ] obrigatoriedade puder ser configurada;
- [ ] ocorrência esperada puder ser configurada;
- [ ] assinatura textual puder ser opcionalmente configurada;
- [ ] usuário puder selecionar pasta raiz;
- [ ] subpastas forem encontradas;
- [ ] PDFs forem identificados;
- [ ] códigos forem identificados pelo nome;
- [ ] obrigatórios ausentes forem apontados;
- [ ] duplicidades forem apontadas;
- [ ] desconhecidos forem apontados;
- [ ] páginas puderem ser contabilizadas;
- [ ] mesclado puder ser validado quando existir;
- [ ] página de assinatura for ignorada corretamente;
- [ ] UI permanecer responsiva;
- [ ] análise puder ser cancelada;
- [ ] erro em um PDF não interromper o lote;
- [ ] resultados puderem ser exportados;
- [ ] regras principais possuírem testes.

---

# 46. Diretriz arquitetural final

Este projeto é um utilitário desktop pequeno.

Manter organização mínima suficiente para:

- separar domínio;
- separar casos de uso;
- isolar persistência;
- isolar biblioteca PDF;
- manter ViewModels simples;
- permitir testes.

Não transformar o projeto em uma arquitetura corporativa genérica.

Antes de criar qualquer abstração, responder:

> Existe mais de uma implementação real ou essa abstração ajuda a isolar uma dependência externa?

Se a resposta for não, provavelmente não criar.

Prioridades:

```text
1. Correção
2. Simplicidade
3. Legibilidade
4. Testabilidade
5. Responsividade
6. Performance suficiente
7. Facilidade de manutenção
```

O sistema deve resolver bem o problema de validação de documentos, sem criar complexidade acidental.
