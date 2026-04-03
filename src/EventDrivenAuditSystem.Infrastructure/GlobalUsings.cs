// System Global usings
global using System.Threading.Channels;

// Libraries used in the code
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Hosting;
global using Microsoft.Extensions.Logging;


// Application layer usings
global using EventDrivenAuditSystem.Application.Common.Interfaces;
global using EventDrivenAuditSystem.Application.Common.Auditing;


// Domain layer usings
global using EventDrivenAuditSystem.Domain.Common;
global using EventDrivenAuditSystem.Domain.Entities;
global using EventDrivenAuditSystem.Domain.Interfaces.Repositories;
global using EventDrivenAuditSystem.Domain.Interfaces.UoW;


// Infrastructure layer usings
global using EventDrivenAuditSystem.Infrastructure.Persistence;
global using EventDrivenAuditSystem.Infrastructure.Persistence.Repositories;
global using EventDrivenAuditSystem.Infrastructure.Persistence.UoW;
global using EventDrivenAuditSystem.Infrastructure.Persistence.Auditing;