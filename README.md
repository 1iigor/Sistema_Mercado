
# Sistema de Supermercado

Projeto desenvolvido em C# com Windows Forms e MySQL.

## Integrantes
- Matheus Braga Oliveira          RA: 922202515
- Igor Ferreira Leite             RA: 923116868
- Igor Do Rosario Jose Baptista   RA: 923205157
- Everton Dias Silvestre Da Silva RA: 923116577
- Pedro Paulo Pontes              RA: 923105318

## Descrição
Sistema desktop para gerenciamento de supermercado contendo:
- CRUD de produtos
- Controle de compras/vendas
- Emissão de nota simples
- Integração com banco de dados MySQL

## Tecnologias Utilizadas
- C#
- Windows Forms
- MySQL
- Visual Studio

## Banco de Dados
Execute o script `database.sql` no MySQL Workbench.

## Configuração da conexão
Ajuste a string de conexão no arquivo:

`Database.cs`

Exemplo:
```csharp
server=localhost;database=supermercado;uid=root;pwd=123456;
```

## Como executar
1. Abra a solução no Visual Studio
2. Execute o script SQL
3. Instale o pacote NuGet:
   - MySql.Data
4. Execute o projeto

## Usuário de teste
Não possui login.
