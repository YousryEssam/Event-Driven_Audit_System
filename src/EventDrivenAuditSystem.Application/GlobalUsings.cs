// Global usings
global using System.Text.Json;

// Libraries used in the code
global using MediatR;
global using FluentValidation;
global using Microsoft.Extensions.DependencyInjection;

// Domain layer usings
global using EventDrivenAuditSystem.Domain.Entities;
global using EventDrivenAuditSystem.Domain.Enums;
global using EventDrivenAuditSystem.Domain.Interfaces.UoW;
global using EventDrivenAuditSystem.Domain.Constants;

// Application layer usings
global using EventDrivenAuditSystem.Application.Common.Auditing;
global using EventDrivenAuditSystem.Application.Common.Results;

global using EventDrivenAuditSystem.Application.Features.Users.Common;
global using EventDrivenAuditSystem.Application.Features.Courses.Common;
global using EventDrivenAuditSystem.Application.Features.Enrollments.Common;
global using EventDrivenAuditSystem.Application.Features.AuditLogs.Common;