# Manual de uso — Document Validator

## 1. Finalidade

O Document Validator verifica se cada subpasta de uma pasta raiz contém os PDFs previstos no catálogo local de modelos documentais. Ele não presume um formato para o nome da subpasta: cada uma pode representar uma matrícula, pessoa ou processo.

O código do modelo presente no **nome do arquivo** é a identificação oficial. Por exemplo, se o modelo `FPDO100` estiver cadastrado, o arquivo `FPDO100_115621.pdf` será associado a ele.

## 2. Antes de começar

1. Confirme que os PDFs estão separados em subpastas dentro de uma pasta raiz.
2. Garanta que você possui permissão de leitura nessas pastas.
3. Cadastre os modelos usados pela sua instalação antes da primeira análise.

Exemplo de organização:

```text
C:\Admissoes\
├── 115621_Jhonatan\
│   ├── FPDO100_115621.pdf
│   ├── FPDO102_115621.pdf
│   └── ADMISSAO_115621.pdf
└── 115622_Maria\
    ├── FPDO100_115622.pdf
    └── ADMISSAO_115622.pdf
```

Arquivos que não são PDF são ignorados. Os PDFs diretamente na pasta raiz não pertencem a uma subpasta e, portanto, não fazem parte do lote analisado.

## 3. Cadastro de modelos documentais

Abra a aba **Modelos documentais**. Cada instalação mantém seu próprio catálogo no banco local; não existe cadastro de cliente.

Para incluir um modelo:

1. Informe o **Código do modelo** exatamente como ele aparece nos nomes dos arquivos, por exemplo `FPDO100`.
2. Informe o **Nome de exibição**. Se ficar vazio, o próprio código será utilizado.
3. Marque **Documento obrigatório** quando sua ausência tornar a pasta incompleta.
4. Clique em **Salvar**.

Em **Opções avançadas**, também é possível configurar:

| Campo | Uso |
| --- | --- |
| Ocorrências esperadas | Quantidade válida daquele modelo por pasta. O mínimo é 1. |
| Assinatura de conteúdo | Texto que deve existir no PDF identificado. É opcional. |
| Modelo ativo | Define se o modelo participa de novas análises. |

Para alterar um item, selecione-o na grade, ajuste os campos e clique em **Salvar**. Para deixar de utilizar um modelo sem apagá-lo, selecione-o e clique em **Desativar modelo selecionado**. Modelos inativos permanecem no catálogo, mas não são usados na análise.

### Recomendações de cadastro

- Use códigos específicos para evitar identificação ambígua; por exemplo, evite cadastrar um código que seja parte de outro código quando isso não for intencional.
- Configure a assinatura de conteúdo apenas quando ela realmente for estável entre os documentos daquele modelo.
- Cadastre somente os modelos que devem ser reconhecidos. Todo PDF sem um código ativo reconhecível será reportado como não reconhecido, exceto quando identificado como mesclado.

## 4. Executar uma análise

1. Na parte superior da tela, clique em **Selecionar** e escolha a pasta raiz, ou informe o caminho no campo **Pasta raiz**.
2. Clique em **Analisar**. A aplicação muda para a aba **Análise** e exibe o progresso na parte inferior.
3. Aguarde a conclusão ou clique em **Cancelar** para interromper a execução atual.

A interface continua responsiva durante o processamento. Se houver falha técnica na leitura de um PDF, apenas a pasta correspondente recebe o status `Error`; as demais continuam sendo analisadas.

### Ordem das verificações

1. Código do modelo no nome do arquivo;
2. presença de modelos obrigatórios;
3. quantidade de ocorrências;
4. leitura e quantidade de páginas;
5. assinatura textual configurada, quando aplicável;
6. comparação complementar com o PDF mesclado, quando houver.

## 5. Como interpretar o resultado

O painel de resumo mostra a quantidade de pastas processadas, status consolidados e tempo total. A grade apresenta, para cada pasta, a matrícula extraída quando possível, quantidade de PDFs, modelos encontrados, pendências e total de páginas individuais/mescladas.

| Status | Significado | Ação recomendada |
| --- | --- | --- |
| `Complete` | Não há pendência ou divergência relevante. | Nenhuma ação. |
| `Incomplete` | Falta pelo menos um modelo obrigatório. | Inclua o PDF faltante ou corrija o cadastro do modelo. |
| `Divergent` | Há duplicidade, quantidade inesperada, arquivo não reconhecido, conteúdo incompatível ou inconsistência do mesclado. | Revise os arquivos e o catálogo. |
| `Error` | Um PDF não pôde ser lido ou houve impedimento técnico na pasta. | Verifique se o arquivo está íntegro, acessível e é um PDF válido. |

### PDF mesclado

O PDF mesclado é uma validação complementar: ele não determina quais documentos deveriam existir. A aplicação tenta reconhecê-lo por indicadores no nome — como `ADMISSAO`, `MESCL`, `UNIFIC` ou `COMPLETO` — ou pelo maior PDF elegível.

Quando a última página contém indicadores de assinatura digital, ela é desconsiderada na comparação de páginas. Se não houver segurança para escolher um candidato entre vários PDFs, a situação é apontada como ambígua em vez de selecionar um arquivo incorreto silenciosamente.

## 6. Exportar CSV

Após uma análise, clique em **Exportar CSV**, escolha o local e informe o nome do arquivo. O arquivo é gerado em UTF-8 com BOM, compatível com Excel sem depender de uma instalação do Excel.

O relatório inclui a pasta, status, modelos ausentes ou duplicados, quantidade de PDFs, páginas individuais e do mesclado, além das observações encontradas.

## 7. Tema e privacidade

Use o botão **Tema escuro** ou **Tema claro**, no canto superior direito, para alternar a aparência da aplicação.

Toda a análise ocorre localmente. Os PDFs, seus textos extraídos e os resultados não são enviados para serviços externos. O banco do catálogo fica em `data/document-validator.db`, junto ao executável.

## 8. Solução de problemas

| Situação | Verificação |
| --- | --- |
| O botão Analisar não produz resultados | Confirme que a pasta raiz existe e possui subpastas contendo PDFs. |
| Um arquivo aparece como não reconhecido | Cadastre ou ative o código correspondente e confirme se ele existe no nome do arquivo. |
| Um documento válido aparece como divergente | Revise a quantidade de ocorrências e a assinatura textual do modelo. |
| O PDF mesclado está incompatível | Confira se os PDFs individuais estão completos e se a página final é realmente uma página de assinatura. |
| Uma pasta tem status Error | Tente abrir o PDF indicado fora da aplicação e confirme permissões de leitura. |
| Preciso remover um modelo do processamento | Selecione-o e use **Desativar modelo selecionado**. |

## 9. Limites da primeira versão

- Não há OCR: PDFs digitalizados sem camada de texto não atendem validações por assinatura de conteúdo.
- Não há histórico permanente de análises.
- A aplicação não altera, move ou exclui os documentos analisados.

