namespace EventDrivenAuditSystem.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuditLogsController : ControllerBase
{
    private readonly ISender _sender;

    public AuditLogsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var logs = await _sender.Send(new GetAuditLogsQuery(), cancellationToken);
        return Ok(logs);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var log = await _sender.Send(new GetAuditLogByIdQuery(id), cancellationToken);
        return log is null ? NotFound() : Ok(log);
    }

    [HttpGet("by-user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var logs = await _sender.Send(new GetAuditLogsByUserIdQuery(userId), cancellationToken);
        return Ok(logs);
    }

    [HttpGet("by-entity")]
    public async Task<IActionResult> GetByEntity([FromQuery] string entityName, [FromQuery] Guid entityId, CancellationToken cancellationToken)
    {
        var logs = await _sender.Send(new GetAuditLogsByEntityQuery(entityName, entityId), cancellationToken);
        return Ok(logs);
    }
}
