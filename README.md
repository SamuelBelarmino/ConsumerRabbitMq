# Consumer RabbitMQ

Projeto de teste desenvolvido em **.NET 9** para consumo de mensagens publicadas em uma fila **RabbitMQ**.

## Objetivo

Este repositório representa a aplicação **consumer** do exercício "Produtor e Consumidor". A API expõe um endpoint `GET` para consultar as mensagens disponíveis na fila configurada no RabbitMQ.

## Tecnologias utilizadas

- .NET 9
- ASP.NET Core Web API
- RabbitMQ
- RabbitMQ.Client

## Como funciona

A aplicação se conecta ao RabbitMQ, associa a fila `cliente.novo` ao exchange `cliente.exchange` com a routing key `rk.cliente.novo` e lê as mensagens disponíveis por meio do endpoint:

- `GET /api/messages`

## Configuração

As credenciais e parâmetros de conexão ficam em `appsettings.json`:

- `HostName`
- `Port`
- `UserName`
- `Password`
- `VirtualHost`
- `ExchangeName`
- `RoutingKey`
- `QueueName`

## Execução

1. Suba o RabbitMQ e o producer.
2. Execute esta aplicação.
3. Acesse o endpoint `GET /api/messages`.

## Observação

Este projeto foi criado como **teste acadêmico**, com foco em demonstrar a integração entre aplicações via fila RabbitMQ de forma simples, objetiva e funcional.
