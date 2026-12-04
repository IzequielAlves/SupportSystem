<p align="center">
    <a href="./README.md">
        <img src="https://cdn.jsdelivr.net/gh/lipis/flag-icons/flags/4x3/us.svg" width="20">
        English (en-US)
    </a>
    <a href="./README.pt-br.md">
        <img src="https://cdn.jsdelivr.net/gh/lipis/flag-icons/flags/4x3/br.svg" width="20">
        Português (pt-BR)
    </a>
</p>

# Sistema de Gerenciamento de Chamados

Plataforma de gerenciamento de chamados com triagem inteligente e automática usando LLMs locais.

# Apresentação

Esse projeto consiste no desenvolvimento de uma plataforma de atendimento que permite os usuários registrarem problemas, dúvidas ou solicitações direcionadas a uma empresa. O intuito é substituir o atendimento de chamados via WhatsApp e permitir a centralização e o gerenciamento destes chamados com maior facilidade numa única plataforma.

Além do aspecto inicial de centralizar as conversas em um ambiente auditável e de domínio da empresa, o sistema também realiza a análise inicial das mensagens, identifica o assunto principal e determina o departamento (setor) mais adequado para resolver o chamado.

O objetivo principal é demonstrar a aplicação de uma Inteligência Artificial local em um programa de utilização real, com prioridade na modularidade, privacidade e facilidade para implantação do Software.

# Funcionalidades

## Atendimentos

- Abertura de chamados;
- Identificação de Usuários (solicitante e atendente);
- Geração automática de número de protocolo;
- Histórico de mensagens e atendimentos;
- Acompanhamento do status atual;

## Triagem Automática (IA)

- Análise automática das mensagens iniciais do chamado;
- Identificação do departamento responsável;
- Classificação de urgência do chamado;
- Geração de resumo da solicitação para o atendente;
- Níveis de confiança na triagem automática;
- Encaminhamento para triagem manual em caso de baixa confiança no resultado;

## Administração

- Painel de gerenciamento de chamados;
- Alteração de status;
- Histórico de atendimentos;
- Gerenciamento por departamento;

## Acessibilidade

- Suporte a múltiplos idiomas (português e inglês);

# Fluxo do Atendimento

1. O solicitante acessa a plataforma e descreve seu problema;
2. O sistema recebe a solicitação e gera um protocolo;
3. A IA analisa a descrição do problema;
4. O chamado é classificado, nomeado e resumido conforme o assunto;
5. O sistema encaminha a solicitação para o departamento responsável;
6. O solicitante recebe uma confirmação do recebimento do chamado;
7. Um atendente humano assume a resolução do chamado;

# Tecnologias Utilizadas

| Tecnologia         | Finalidade                        |
| ------------------ | --------------------------------- |
| C# / ASP\.NET Core | Backend e regras de negócio       |
| React + TypeScript | Frontend / Interface do usuário   |
| PostgreSQL         | Banco de Dados para persistência  |
| Ollama             | Execução local do modelo de IA    |
| Qwen               | Modelo de IA usado para a triagem |
| Docker             | Facilitar a implementação         |

# Documentação

Você pode acompanhar toda a documentação da arquitetura do projeto [aqui](./docs/pt-BR/DOCS.MD).

# Instalação e Execução

Esse e outros tópicos serão adicionados conforme o desenvolvimento do projeto avançar.

# Demonstração

Em breve...
