💰 Fintech

Aplicação Fintech desenvolvida em .NET 10, estruturada em Clean Architecture e orquestrada com .NET Aspire, com um aplicativo mobile nativo em .NET MAUI consumindo a API.

🚀 Tecnologias
.NET 10
.NET Aspire (orquestração de serviços — AppHost + ServiceDefaults)
.NET MAUI (aplicativo mobile)
Docker (containerização dos serviços)
Clean Architecture (separação em camadas Domain, Application e Infrastructure)
🏗️ Arquitetura

O projeto segue os princípios de Clean Architecture, dividido em camadas bem definidas:

Fintech.AppHost            → Orquestração dos serviços (.NET Aspire)
Fintech.ServiceDefaults    → Configurações compartilhadas entre serviços
Fintech.Domain             → Entidades e regras de negócio
Fintech.Application        → Casos de uso e lógica de aplicação
Fintech.Infrastructure     → Acesso a dados e integrações externas
Fintech                    → API principal
Fintech-Mobile             → Aplicativo mobile (.NET MAUI)

Essa separação garante baixo acoplamento entre as camadas, facilitando manutenção, testes e evolução do sistema.

📱 Aplicativo Mobile

O app mobile foi desenvolvido em .NET MAUI, consumindo a API para oferecer a experiência Fintech diretamente no celular (Android/iOS), com o mesmo código-fonte compartilhado entre as plataformas.

🐳 Executando com Docker

O projeto já vem preparado com docker-compose para subir os serviços necessários:

bash
docker-compose up -d
▶️ Como rodar o projeto
bash
# Clone o repositório
git clone https://github.com/welinton19/Fintech.git

# Acesse a pasta do projeto
cd Fintech

# Restaure as dependências
dotnet restore

# Execute via Aspire (orquestra API e demais serviços)
dotnet run --project Fintech.AppHost
📌 Observações

Este repositório contém a API e o aplicativo mobile. A versão web em Blazor está sendo desenvolvida em um repositório separado.

Desenvolvido por Welinton Gomes
