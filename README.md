# 💰 Gerenciador de Empréstimos

Sistema desktop desenvolvido em **C# utilizando Windows Forms e MySQL** para gerenciamento completo de **clientes, empréstimos e controle de parcelas**.

O objetivo do projeto é simular um sistema utilizado por empresas financeiras para controlar operações de crédito, permitindo o cadastro de clientes, criação de empréstimos, geração automática de parcelas e gerenciamento de pagamentos.

---

# 📷 Telas do Sistema

## 🔐 Tela de Login

<img src="Docs/Imagem-Form-Login.jpeg" width="800">

## 👤 Cadastro de Clientes

<img src="Docs/Imagem-Form-Cadastro-Cliente.jpeg" width="800">

## 💰 Cadastro de Empréstimos

<img src="Docs/Imagem-Form-Novos-Emprestimos.jpeg" width="800">

## 💳 Pagamento de Empréstimos

<img src="Docs/Imagem-Form-Pagamento-Emprestimos.jpeg" width="800">

## 📲 Cobrança de Parcelas

<img src="Docs/Imagem-Form-Cobranca.jpeg" width="800">

---

# ⚙️ Funcionalidades

O sistema possui diversas funcionalidades voltadas para o controle financeiro de empréstimos.

### 👤 Gestão de Clientes

* Cadastro de clientes pessoa física e jurídica
* Armazenamento de dados pessoais e endereço
* Upload de imagem do cliente
* Consulta e edição de registros

### 💰 Controle de Empréstimos

* Cadastro de novos empréstimos
* Definição de juros **mensal ou diário**
* Cálculo automático do valor total do empréstimo
* Geração automática das parcelas

### 📊 Controle de Parcelas

* Registro das parcelas em **contas a receber**
* Consulta de parcelas abertas, pagas ou atrasadas
* Atualização automática de status

### 💳 Pagamentos

* Registro de pagamento das parcelas
* Atualização automática de valores pagos
* Registro da data de pagamento

### 🔄 Estorno de Pagamentos

* Estorno de parcelas pagas
* Registro do motivo do estorno
* Histórico de estornos realizados

### 🔐 Controle de Acesso

* Sistema de login
* Senhas protegidas com **BCrypt**
* Controle de permissões por funcionário

### 📲 Cobrança de Clientes

* Integração com **WhatsApp Web**
* Envio de mensagens de cobrança

### 📝 Lembretes Internos

* Sistema de lembretes para funcionários
* Organização de tarefas

---

# 🛠 Tecnologias Utilizadas

O projeto foi desenvolvido utilizando as seguintes tecnologias:

* **C#**
* **.NET**
* **Windows Forms**
* **MySQL Server**
* **MySQL Connector**
* **BCrypt.Net** (Hash de senha)

---

# 🗄 Estrutura do Banco de Dados

O sistema utiliza um banco relacional com as principais tabelas:

* `cliente`
* `emprestimos`
* `conta_receber`
* `funcionario`
* `funcionario_tela_privilegio`
* `telas_sistema`
* `modelo_mensagem`
* `lembrete`
* `estorno_pagamento`

O banco possui **relacionamentos com chaves estrangeiras** garantindo integridade dos dados.

---

# 📁 Estrutura do Projeto

```
src/
├── Emprestimos.Domain           Modelos, cálculos e validações
├── Emprestimos.Application      Regras de negócio e interfaces
├── Emprestimos.Infrastructure   Banco de dados e serviços externos
└── Emprestimos.UI               Telas do sistema
tests/
└── Emprestimos.Tests            Testes automáticos
```

Dentro de cada projeto, os arquivos ficam separados por assunto: `Acesso`, `Clientes`, `Funcionarios`, `Emprestimos`, `Pagamentos`, `Cobranca` e `Lembretes`.

No `Emprestimos.UI`, cada formulário tem sua própria pasta, como `Forms/Clientes/CadastroCliente`.

---

# 🚀 Como Executar o Projeto

## 1️⃣ Clonar o Repositório

```bash
git clone https://github.com/Marcxz24/Gerenciador_Emprestimos.git
```

---

# 2️⃣ Abrir no Visual Studio

Abra o arquivo da solução:

```
Gerenciador de Emprestimos.sln
```

---

# 3️⃣ Restaurar o Banco de Dados

O banco de dados está disponível na pasta:

```
database
```

Arquivo:

```
emprestimosbd.sql
```

Este arquivo já contém:

* Criação do banco
* Criação das tabelas
* Relacionamentos
* Usuário inicial do sistema
* Estrutura completa do banco

### Como restaurar

1. Instale o **MySQL Server**
2. Abra o **MySQL Workbench**
3. Acesse:

```
Server → Data Import
```

4. Selecione:

```
Import from Self-Contained File
```

5. Escolha o arquivo:

```
Database/db_emprestimos_v2.sql
```

6. Clique em **Start Import**

O banco será criado automaticamente.

---

# ⚙️ Configurar Conexão com o Banco

O endereço e a senha do banco ficam em um arquivo `conexao.json`, que não vai para o Git.

1. Na pasta `src/Emprestimos.UI`, copie o `conexao.exemplo.json` com o nome `conexao.json`.
2. Preencha com os dados do seu MySQL:

```json
{
  "servidor": "localhost",
  "porta": 3306,
  "usuario": "SEU_USUARIO",
  "senha": "SUA_SENHA"
}
```

Se a senha tiver `\` ou `"`, escreva `\\` ou `\"`.

---

# 🖧 Usar em Várias Máquinas

O MySQL fica em um PC da rede (o servidor) e os outros abrem o sistema usando esse mesmo banco.

### No PC servidor

1. Defina um IP fixo (exemplo: `192.168.0.10`) e desative a suspensão automática.
2. No `my.ini`, na seção `[mysqld]`, use `bind-address=0.0.0.0` e reinicie o serviço do MySQL.
3. Execute o `Database/criar_usuario_rede.sql`, ajustando a faixa de IP e a senha.
4. No Firewall do Windows, libere a porta TCP `3306` somente para a rede local. Não abra essa porta no roteador.

### Gerar o sistema para instalar

```bash
dotnet publish src/Emprestimos.UI -c Release -r win-x64 --self-contained true -o publicacao
```

### Em cada PC

1. Copie a pasta `publicacao` para um local onde o usuário possa gravar, como `C:\GerenciadorEmprestimos`.
2. Dentro dela, copie o `conexao.exemplo.json` com o nome `conexao.json` e coloque o IP do servidor.
3. Execute o `Gerenciador de Emprestimos.exe`.

O backup deve ser feito no PC servidor, onde o MySQL está instalado.

---

# ▶️ Executar o Sistema

Após configurar o banco:

1. Compile o projeto no **Visual Studio**
2. Execute a aplicação

O sistema iniciará normalmente.

---

# 🎯 Objetivo do Projeto

Este projeto foi desenvolvido com finalidade **educacional**, com foco no aprendizado de:

* Desenvolvimento de aplicações desktop
* Manipulação de banco de dados
* Regras de negócio financeiras
* Segurança de autenticação
* Estruturação de sistemas completos

---

# 👨‍💻 Desenvolvedor

**Marco Antônio**

Projeto desenvolvido para estudo e prática de desenvolvimento em **C# e banco de dados MySQL**.

---
