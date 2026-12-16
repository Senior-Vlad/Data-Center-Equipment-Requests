# Project Assignment
## The goal is to build a small backend system for equipment preparation requests in a fictional data center.
### The idea:
*** The user enters and submits a request to deploy N-amount servers of type T on a data center of type DC (with optional comments). 
The system received a request, processes it and then registers it.
In a more detailed approach - the system receives a request, verifies it if the entered data is valid (for example - if the server type is appropriate for the data center). After it validated an entry data, a request is saved as a submitted entity. Then, it is proceced (imitation) after what, if everything is successful - registered as active server/-s on a data center.
Important to mention, a user can edit/delete a request while it's in a draft stage (has not been submitted yet).
### A short representation of how system works:
#### A project is divided into a few layers:
#### Domain | Application | Infrastructure | Service <sub>Domain.Tests</sub> 
##### Domain - is by it self. Contains a objects (POCOs), businness logic.
##### Application - references Domain to let other layers work with Domain access via defined contracts. It's main goal is the orchestration.
##### Infrastructure - implements the interfaces defined in Application (storage, HTTP clients, queue)  and Domain enforces the transition to Submitted. 
##### Requests.API - receives user's requests, processes them and decides whether to proceed further or not. Launches a series of validations, calls Catalog.API for additional validation in order to confirm if the request is valid and can be processed. If positive - records the request and sets a status "submitted" via Infrastructure. If negative - rejects and depending on a case rejects completely or sets for a retry try. Informs a user of these kind of outcomes with specific status code and message. Sends a request further (queue) to Processing.Worker in case of positive outcome in order to let the worker to process it (imitation) and store the request and register it's server/-s into a data center. References Application (for the Domain purposes and Infrastucture (registration))
##### Catalog.API - accepts requests from Requests.API in order to answer if the request can be pushed further via verifying the acceptance criteria of the data center - if a data center can work with such kind of server/-s. Technically, answers yes/no via HTTP.References Application (for the Domain purposes and Infrastucture (registration))
##### Processing.Worker - processes requests that are in a queue, manages them in case if any of them has to be rejected due to, for example, too long unresponsibility or other defined criterias. If case of success - stores a request in a storage. A respective result can be retrieved back by a user via sending a retrieve request to Request API. References Application (for the Domain purposes and Infrastucture (registration))

### Requirements:
#### C#, .NET 10, ASP.NET Core 10, xUnit v3, layered architecture. Cosmos DB (later) 

## Scope: Build Locally ($0) vs. Draw / Explain Only

| Build Locally ($0) | Draw / Explain Only |
|---|---|
| APIs, WOrker, in-memory -> Cosmos DB & Service bus emulators, Microsoft Entra ID, Docker Compose, Azure Retail Prices seed, .NET Aspire dashboard* | Azure Container Apps, Registry, API Management, Managed Identity, Cost & Budget Alerts*, Bicep & GitHubActions (OIDC) |

from the repository root:
```bash
dotnet build
dotnet test
```