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

# Support Ticket Management System

Ticket management platform with AI-powered automatic triage using local LLMs.

# Presentation

This project involves the development of a support platform that allows users to log issues, questions, or requests directed at a company. The goal is to replace the handling of support tickets trough instant messaging apps and enable the centralization and management of these tickets more easily within a single platform.

Beyond the initial aspect to centralize messages in an auditable platform and in the enterprise domains, the system also performs an initial analysis on requester messages, identifies the main subject and determines the most suitable department to answer the request.

The main objective is to demonstrate a local AI application on a real usage program, with a focus on modularity, privacy and ease of deployment.

# Features

## Ticket Handling

- Opening support tickets;
- User identification (requester and attendant);
- Automatic generation of ticket numbers;
- Ticket and messages history;
- Ticket status tracking;

## Automatic Triage (AI)

- Automatic triage of the initial messages in a support ticket;
- Automatic identification of the responsible department;
- Automatic urgency classification;
- Generation of a summary for support tickets for the attendant;
- Forwards for human triage if there is low confidence in the results;

## Administration

- Support administration panel;
- Status management;
- Support history;
- department management;

## Accessibility

- Multi-language support (Portuguese and English);

# Service workflow

1. Requester accesses the platform and describes their problem;
2. The system receives the request and generates a protocol number;
3. AI analyzes the problem description;
4. The Ticket is classified, named and summarized according to its subject matter;
5. The system forwards the ticket for the responsible department;
6. The requester receives a confirmation regarding their ticket;
7. A human agent takes over the resolution of the support ticket;

# Technologies Used

| Technologie        | Why i'm using              |
| ------------------ | -------------------------- |
| C# / ASP\.NET Core | Backend and domain rules   |
| React + TypeScript | Frontend / User interface  |
| PostgreSQL         | Database                   |
| Ollama             | Local AI execution         |
| Qwen               | AI model used              |
| Docker             | Facilitates implementation |

# System Documentation

You can read our documentation at [here](./docs/en-US/DOCS.MD).

# Installation and execution

This topic and others will be added in the near future.

# Demo

Coming soon...
