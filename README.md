# 🎓 Sistema de Gerenciamento Escolar

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Status](https://img.shields.io/badge/status-concluído-brightgreen?style=for-the-badge)

Aplicação desktop para centralizar os cadastros de uma escola, controlar matrículas de alunos e vínculos de professores com disciplinas e emitir relatórios gerenciais, com exportação em CSV e TXT.

Projeto final da disciplina **Linguagem de Programação II**, do **IFMG – Campus São João Evangelista**.

## 📑 Sumário

- [Funcionalidades](#-funcionalidades)
- [Regras de negócio](#-regras-de-negócio)
- [Tecnologias](#-tecnologias)
- [Arquitetura](#-arquitetura)
- [Estrutura do projeto](#-estrutura-do-projeto)
- [Modelo de dados](#-modelo-de-dados)
- [Como executar](#-como-executar)
- [Capturas de tela](#-capturas-de-tela)
- [Roteiro de testes](#-roteiro-de-testes)
- [Solução de problemas](#-solução-de-problemas)
- [Melhorias futuras](#-melhorias-futuras)
- [Autores](#-autores)

## ✨ Funcionalidades

- [x] Tela inicial com visão geral (totais de alunos, professores e disciplinas) e acesso rápido
- [x] Cadastro de alunos (incluir, consultar, editar e excluir)
- [x] Cadastro de professores (incluir, consultar, editar e excluir)
- [x] Cadastro de disciplinas (incluir, consultar, editar e excluir)
- [x] Matrículas e vínculos por disciplina, com as duas listas na mesma tela
- [x] Relatório de alunos por disciplina
- [x] Relatório de professores por disciplina
- [x] Resumo das disciplinas (código e carga horária)
- [x] Filtro por disciplina nos relatórios
- [x] Exportação dos relatórios em CSV e TXT

## 📏 Regras de negócio

- Campos obrigatórios não podem ficar vazios.
- Matrícula, identificação funcional e código da disciplina são únicos.
- A carga horária não pode ser negativa.
- Nomes, e-mails e datas de nascimento são validados antes de gravar.
- Um aluno pode cursar várias disciplinas, e um professor pode lecionar várias.
- A mesma pessoa não pode ser vinculada duas vezes à mesma disciplina.
- Registros com vínculos só podem ser excluídos depois que os vínculos forem removidos.
- Toda operação informa o resultado e aponta os dados inválidos.

## 🛠 Tecnologias

| Camada | Tecnologia |
|---|---|
| Linguagem | C# |
| Plataforma | .NET 8 |
| Interface | Windows Forms |
| Banco de dados | MySQL |
| Acesso a dados | MySqlConnector (ADO.NET, consultas parametrizadas) |

## 🧱 Arquitetura

O sistema é dividido em camadas, e cada uma só conversa com a seguinte:

```text
Forms  →  Services  →  Data  →  MySQL
(telas)   (regras)    (SQL)
```

- **Forms:** telas Windows Forms. Não executam SQL e não aplicam regras de negócio.
- **Services:** validam os dados e devolvem um `Resultado` (sucesso ou erro, com a mensagem a exibir).
- **Data:** repositórios que executam o SQL com parâmetros, o que evita SQL Injection.
- **Models:** classes que representam as tabelas.
- **Reports:** geração dos arquivos de relatório.

## 📁 Estrutura do projeto

```text
gerenciamento-escolar/
├── database/
│   └── schema.sql                  # Criação do banco e das tabelas
├── docs/
│   └── screenshots/                # Capturas de tela
├── src/
│   └── GerenciamentoEscolar/
│       ├── Data/                   # Conexão e repositórios (SQL)
│       ├── Forms/                  # Telas do sistema
│       ├── Models/                 # Aluno, Professor, Disciplina, RelatorioDados
│       ├── Reports/                # Geração e exportação (CSV e TXT)
│       ├── Services/               # Validações e regras de negócio
│       ├── appsettings.example.json
│       ├── GerenciamentoEscolar.csproj
│       └── Program.cs
├── .gitignore
├── gerenciamento-escolar.sln
└── README.md
```

## 🗄 Modelo de dados

```mermaid
erDiagram
    Aluno ||--o{ MatriculaAluno : "possui"
    Disciplina ||--o{ MatriculaAluno : "recebe"
    Professor ||--o{ VinculoProfessor : "possui"
    Disciplina ||--o{ VinculoProfessor : "recebe"

    Aluno {
        int IdAluno PK
        string Matricula UK
        string Nome
        date DataNascimento
        string Email
    }
    Professor {
        int IdProfessor PK
        string IdentificacaoFuncional UK
        string Nome
        string Email
        string AreaAtuacao
    }
    Disciplina {
        int IdDisciplina PK
        string Codigo UK
        string Nome
        int CargaHoraria
    }
    MatriculaAluno {
        int IdAluno PK, FK
        int IdDisciplina PK, FK
    }
    VinculoProfessor {
        int IdProfessor PK, FK
        int IdDisciplina PK, FK
    }
```

As chaves estrangeiras usam `ON DELETE RESTRICT`, então o próprio banco impede excluir quem ainda tem vínculos.

## 🚀 Como executar

### Pré-requisitos

- Windows 10 ou 11 (Windows Forms só roda no Windows)
- [SDK do .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/) 8.0 ou superior e MySQL Workbench
- Visual Studio 2022 com a carga de trabalho **Desenvolvimento para desktop com .NET** (opcional, para abrir pelo `.sln`)

### Passo a passo

1. Clone o repositório:

   ```bash
   git clone https://github.com/Felipe-m-s/gerenciamento-escolar.git
   cd gerenciamento-escolar
   ```

2. No MySQL Workbench, abra e execute o script `database/schema.sql`. Ele cria o banco `gerenciamento_escolar` e as tabelas.

3. Crie o arquivo de configuração a partir do exemplo:

   ```bash
   copy src\GerenciamentoEscolar\appsettings.example.json src\GerenciamentoEscolar\appsettings.json
   ```

4. Abra o `appsettings.json` e informe seu usuário e sua senha do MySQL:

   ```json
   {
     "ConnectionStrings": {
       "Default": "Server=localhost;Port=3306;Database=gerenciamento_escolar;User ID=SEU_USUARIO;Password=SUA_SENHA;"
     }
   }
   ```

   Esse arquivo está no `.gitignore` e nunca vai para o repositório.

5. Execute:

   ```bash
   dotnet run --project src/GerenciamentoEscolar
   ```

   Ou abra `gerenciamento-escolar.sln` no Visual Studio e pressione **F5**.

## 🖼 Capturas de tela

### Tela inicial

<p align="center">
  <img src="docs/screenshots/inicio.png" width="85%" alt="Tela inicial com totais e acesso rápido">
</p>

### Cadastros e matrículas

<p align="center">
  <img src="docs/screenshots/alunos.png" width="48%" alt="Cadastro de alunos">
  <img src="docs/screenshots/matriculas.png" width="48%" alt="Matrículas e vínculos por disciplina">
</p>

### Relatórios e exportação

<p align="center">
  <img src="docs/screenshots/relatorios.png" width="48%" alt="Relatório de alunos por disciplina">
  <img src="docs/screenshots/exportacao.png" width="48%" alt="Exportação do relatório em CSV ou TXT">
</p>

## ✅ Roteiro de testes

| # | Cenário | Resultado esperado | OK |
|---|---|---|---|
| 1 | Incluir, consultar, editar e excluir nos três cadastros | Dados atualizados na grade e no banco | ✅ |
| 2 | Adicionar e remover aluno de uma disciplina | Lista e banco atualizados | ✅ |
| 3 | Adicionar e remover professor de uma disciplina | Lista e banco atualizados | ✅ |
| 4 | Fechar e reabrir o programa | Dados preservados | ✅ |
| 5 | Gerar os três relatórios, com e sem filtro | Dados corretos | ✅ |
| 6 | Salvar com campo obrigatório vazio | Operação bloqueada com mensagem | ✅ |
| 7 | Cadastrar identificador duplicado | Operação bloqueada com mensagem | ✅ |
| 8 | Informar carga horária negativa | Operação bloqueada com mensagem | ✅ |
| 9 | Repetir um vínculo | Operação bloqueada com mensagem | ✅ |
| 10 | Excluir registro com vínculos | Operação bloqueada com mensagem | ✅ |

## 🩺 Solução de problemas

| Problema | Causa provável | Solução |
|---|---|---|
| `FileNotFoundException` para `appsettings.json` ao abrir | O arquivo não foi criado | Faça o passo 3 do [Como executar](#-como-executar) |
| `Access denied for user` | Usuário ou senha incorretos | Confira o `appsettings.json` |
| `Unable to connect to any of the specified MySQL hosts` | MySQL parado ou porta diferente | Inicie o serviço do MySQL e confira `Server` e `Port` |
| `Unknown database 'gerenciamento_escolar'` | O `schema.sql` não foi executado | Execute o script no MySQL Workbench |
| O projeto não compila no Linux ou macOS | Windows Forms é exclusivo do Windows | Use Windows 10 ou 11 |

## 🔭 Melhorias futuras

- Armazenar senhas de conexão fora do arquivo de texto (variáveis de ambiente ou *user secrets*)
- Exportação dos relatórios em PDF
- Busca e paginação nas listagens
- Controle de notas e frequência
- Testes automatizados para os services

## 👥 Autores

<div align="center">

| [![Clésio Adriano de Carvalho Filho](https://github.com/clesioadriano14.png?size=120)](https://github.com/clesioadriano14) | [![Felipe Martins dos Santos](https://github.com/Felipe-m-s.png?size=120)](https://github.com/Felipe-m-s) |
|:---:|:---:|
| **Clésio Adriano de Carvalho Filho** | **Felipe Martins dos Santos** |
| [![GitHub](https://img.shields.io/badge/GitHub-clesioadriano14-181717?style=for-the-badge&logo=github)](https://github.com/clesioadriano14) | [![GitHub](https://img.shields.io/badge/GitHub-Felipe--m--s-181717?style=for-the-badge&logo=github)](https://github.com/Felipe-m-s) |
| [![LinkedIn](https://img.shields.io/badge/LinkedIn-Cl%C3%A9sio%20Adriano-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/clesio-adriano/) | [![LinkedIn](https://img.shields.io/badge/LinkedIn-Felipe%20Santos-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/felipe-santos-053953206) |

</div>

---

Projeto desenvolvido para fins acadêmicos no IFMG – Campus São João Evangelista.