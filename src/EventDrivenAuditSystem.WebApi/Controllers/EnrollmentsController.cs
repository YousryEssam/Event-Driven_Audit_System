namespace EventDrivenAuditSystem.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EnrollmentsController : ControllerBase
{
    private readonly ISender _sender;

    public EnrollmentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var enrollments = await _sender.Send(new GetEnrollmentsQuery(), cancellationToken);
        return Ok(enrollments);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var enrollment = await _sender.Send(new GetEnrollmentByIdQuery(id), cancellationToken);
        return enrollment is null ? NotFound() : Ok(enrollment);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateEnrollmentCommand(request.UserId, request.CourseId, request.Status),
            cancellationToken);

        return result.ToActionResult(this, id => CreatedAtAction(nameof(GetById), new { id }, new { id }));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEnrollmentRequest request, CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("Route id does not match payload id.");
        }

        var result = await _sender.Send(
            new UpdateEnrollmentCommand(request.Id, request.UserId, request.CourseId, request.Status),
            cancellationToken);

        return result.ToActionResult(this, () => NoContent());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteEnrollmentCommand(id), cancellationToken);
        return result.ToActionResult(this, () => NoContent());
    }
}
