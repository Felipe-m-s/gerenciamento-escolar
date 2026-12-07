# 🎓 Sistema de Gerenciamento Escolar

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Status](https://img.shields.io/badge/status-em_desenvolvimento-yellow?style=for-the-badge)

Aplicação desktop para centralizar os cadastros de uma escola, controlar matrículas de alunos e vínculos de professores com disciplinas e emitir relatórios gerenciais.

Projeto final da disciplina **Linguagem de Programação II**, do **IFMG – Campus São João Evangelista**.

## 📑 Sumário

- [Funcionalidades](#-funcionalidades)
- [Regras de negócio](#-regras-de-negócio)
- [Tecnologias](#-tecnologias)
- [Estrutura do projeto](#-estrutura-do-projeto)
- [Modelo de dados](#-modelo-de-dados)
- [Como executar](#-como-executar)
- [Roteiro de testes](#-roteiro-de-testes)
- [Autores](#-autores)

## ✨ Funcionalidades

> Marque cada item conforme for implementado.

- [ ] Tela inicial com menu de navegação
- [ ] Cadastro de alunos (incluir, consultar, editar e excluir)
- [ ] Cadastro de professores (incluir, consultar, editar e excluir)
- [ ] Cadastro de disciplinas (incluir, consultar, editar e excluir)
- [ ] Matrículas e vínculos por disciplina, com as duas listas na mesma tela
- [ ] Relatório de alunos por disciplina
- [ ] Relatório de professores por disciplina
- [ ] Resumo das disciplinas (código e carga horária)
- [ ] Impressão ou exportação dos relatórios

## 📏 Regras de negócio

- Campos obrigatórios não podem ficar vazios.
- Matrícula, identificação funcional e código da disciplina são únicos.
- A carga horária não pode ser negativa.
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
| Acesso a dados | MySqlConnector (ADO.NET) |

## 📁 Estrutura do projeto

```text
gerenciamento-escolar/
├── database/
│   └── schema.sql                 # Criação do banco e das tabelas
├── docs/
│   └── screenshots/               # Capturas de tela
├── src/
│   └── GerenciamentoEscolar/
│       ├── Models/                # Aluno, Professor, Disciplina
│       ├── Data/                  # Conexão e repositórios (SQL)
│       ├── Services/              # Validações e regras de negócio
│       ├── Forms/                 # Telas do sistema
│       ├── Reports/               # Geração, impressão e exportação
│       └── appsettings.example.json
├── .gitignore
└── README.md
```

O fluxo entre as camadas é `Forms → Services → Data → MySQL`. As telas não executam SQL diretamente.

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

## 🚀 Como executar

### Pré-requisitos

- Windows 10 ou 11
- [SDK do .NET 8](https://dotnet.microsoft.com/download)
- Visual Studio com a carga de trabalho **Desenvolvimento para desktop com .NET**
- [MySQL Server](https://dev.mysql.com/downloads/mysql/) e MySQL Workbench

### Passo a passo

1. Clone o repositório:

   ```bash
   git clone https://github.com/SEU-USUARIO/gerenciamento-escolar.git
   cd gerenciamento-escolar
   ```

2. No MySQL Workbench, execute o script `database/schema.sql`.

3. Crie o arquivo de configuração a partir do exemplo:

   ```bash
   copy src\GerenciamentoEscolar\appsettings.example.json src\GerenciamentoEscolar\appsettings.json
   ```

4. Em `appsettings.json`, informe seu usuário e sua senha do MySQL. Esse arquivo não é versionado.

5. Execute:

   ```bash
   dotnet run --project src/GerenciamentoEscolar
   ```

## 🖼 Capturas de tela

_Em breve._

<!--
![Tela inicial](docs/screenshots/inicio.png)
![Matrículas e vínculos](docs/screenshots/matriculas.png)
![Relatórios](docs/screenshots/relatorios.png)
-->

## ✅ Roteiro de testes

| # | Cenário | Resultado esperado | OK |
|---|---|---|---|
| 1 | Incluir, consultar, editar e excluir nos três cadastros | Dados atualizados na grade e no banco | ⬜ |
| 2 | Adicionar e remover aluno de uma disciplina | Lista e banco atualizados | ⬜ |
| 3 | Adicionar e remover professor de uma disciplina | Lista e banco atualizados | ⬜ |
| 4 | Fechar e reabrir o programa | Dados preservados | ⬜ |
| 5 | Gerar os três relatórios, com e sem filtro | Dados corretos | ⬜ |
| 6 | Salvar com campo obrigatório vazio | Operação bloqueada com mensagem | ⬜ |
| 7 | Cadastrar identificador duplicado | Operação bloqueada com mensagem | ⬜ |
| 8 | Informar carga horária negativa | Operação bloqueada com mensagem | ⬜ |
| 9 | Repetir um vínculo | Operação bloqueada com mensagem | ⬜ |
| 10 | Excluir registro com vínculos | Operação bloqueada com mensagem | ⬜ |

## 👥 Autores

<div align="center">

| [![Clésio Adriano de Carvalho Filho](https://github.com/clesioadriano14.png?size=120)](https://github.com/clesioadriano14) | [![Felipe Martins dos Santos](https://github.com/Felipe-m-s.png?size=120)](https://github.com/Felipe-m-s) |
|:---:|:---:|
| **Clésio Adriano de Carvalho Filho** | **Felipe Martins dos Santos** |
| [![GitHub](https://img.shields.io/badge/GitHub-clesioadriano14-181717?style=for-the-badge&logo=github)](https://github.com/clesioadriano14) | [![GitHub](https://img.shields.io/badge/GitHub-Felipe--m--s-181717?style=for-the-badge&logo=github)](https://github.com/Felipe-m-s) |
| [![LinkedIn](https://img.shields.io/badge/LinkedIn-Cl%C3%A9sio%20Adriano-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/clesio-adriano/) | [![LinkedIn](https://img.shields.io/badge/LinkedIn-Felipe%20Santos-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/felipe-santos-053953206) |

</div>

---

Projeto desenvolvido para fins acadêmicos.
