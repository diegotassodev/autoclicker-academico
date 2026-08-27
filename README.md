# AutoClicker

Aplicação web em ASP.NET Core para executar cliques esquerdos automaticamente em intervalos configuráveis.

## Objetivo acadêmico


Podemos compreender sistematicamente essa aplicação como uma que: 

1. Iniciar e para um autoclicker por uma interface web.
- Configurar o intervalo entre cliques, de `1` a `60000` milissegundos, não necessariamente práticos porque chamamos um processo.
- Consultar o estado atual da aplicação por uma API HTTP.


Este projeto também serve para validar, de forma prática, a comunicação entre requisições HTTP e processos do sistema operacional. Uma requisição para iniciar o autoclicker passa pelo controller da API, aciona um serviço .NET e, em seguida, executa o processo externo `ydotool` para realizar cada clique.

Essa integração permite observar o ciclo completo de uma operação: 

1. Recebimento e validação dos dados HTTP, 
2. Controle do ciclo de vida do serviço,
3. Criação de processos 
4. Tratamento de erros ou códigos de saída. 

O objetivo é analisar como uma aplicação web coordena recursos externos e quais impactos de latência, concorrência e disponibilidade podem ocorrer quando uma requisição depende de um processo do sistema.

## Requisitos

- Linux com Wayland.
- SDK do .NET 10.
- `ydotool` instalado e configurado para enviar cliques.

Verifique o SDK instalado com:

```bash
dotnet --version
```

## Como executar

Na raiz do projeto, restaure as dependências e compile:

```bash
dotnet restore
dotnet build
```

Inicie a aplicação com:

```bash
dotnet run
```

Depois, abra [https://localhost:7161](https://localhost:7161) no navegador. Também é possível acessar a aplicação por `http://localhost:5118`.

## API

### Iniciar

```http
POST /api/autoclicker/start
Content-Type: application/json

{"intervalMs":500}
```

### Parar

```http
POST /api/autoclicker/stop
```

### Consultar status

```http
GET /api/autoclicker/status
```

O valor de `intervalMs` representa o intervalo entre os cliques em milissegundos.