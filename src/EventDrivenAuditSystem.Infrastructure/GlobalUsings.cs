// Libraries used in the code
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;


// Application layer usings
global using EventDrivenAuditSystem.Application.Common.Interfaces;


// Domain layer usings
global using EventDrivenAuditSystem.Domain.Common;
global using EventDrivenAuditSystem.Domain.Entities;
global using EventDrivenAuditSystem.Domain.Interfaces.UoW;
global using EventDrivenAuditSystem.Domain.Interfaces.Repositories;


// Infrastructure layer usings
global using EventDrivenAuditSystem.Infrastructure.Persistence;
global using EventDrivenAuditSystem.Infrastructure.Persistence.UoW;
global using EventDrivenAuditSystem.Infrastructure.Persistence.Repositories;