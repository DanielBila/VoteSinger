# 🗳️ VoteSinger — Apuração de votos

Aplicação de console em **C# / .NET 8** que lê um arquivo CSV com votos de uma votação de cantores e mostra o **total de votos de cada candidato**, em ordem alfabética.

O projeto pratica leitura de arquivos e o uso de **coleções genéricas** (`SortedDictionary<TKey, TValue>`).

## ✨ Funcionalidades

- Leitura de um arquivo texto/CSV linha a linha com `StreamReader`
- Soma dos votos por candidato usando `SortedDictionary` (resultado já sai ordenado pelo nome)
- Ignora linhas em branco e espaços extras
- Tratamento de erros: arquivo inexistente, erro de leitura e formato inválido

## 📄 Formato do arquivo

Cada linha tem o nome do candidato e a quantidade de votos, separados por vírgula. O mesmo candidato pode aparecer em várias linhas (por exemplo, votos de urnas diferentes). Há um exemplo pronto em [`votes.csv`](votes.csv):

```csv
Alex Blue,15
Maria Green,22
Bob Brown,21
Alex Blue,30
```

## 🚀 Como executar

Pré-requisito: [.NET SDK 8](https://dotnet.microsoft.com/download) ou superior.

```bash
git clone https://github.com/DanielBila/VoteSinger.git
cd VoteSinger
dotnet run --project VoteSinger
```

Quando o programa pedir, informe o caminho completo do arquivo:

```
Enter file full path: C:\projetos\VoteSinger\votes.csv
Alex Blue: 76
Bob Brown: 61
Maria Green: 71
```

## 🧠 Conceitos aplicados

- `SortedDictionary` para agrupar e ordenar dados por chave
- Leitura de arquivos com `StreamReader` e bloco `using`
- Tratamento de exceções (`FileNotFoundException`, `IOException`, `FormatException`)

## 🛠️ Tecnologias

- C#
- .NET 8
- Aplicação de console

## 👤 Autor

**Daniel Bila** — [GitHub](https://github.com/DanielBila)
