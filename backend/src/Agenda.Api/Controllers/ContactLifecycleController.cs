using Agenda.Application.Contacts;
using Agenda.Application.Contacts.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/contacts")]
public sealed class ContactLifecycleController(ISender sender) : ControllerBase
{
    [HttpDelete("{contactId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid contactId,
        CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteContactCommand(contactId), cancellationToken);
        return NoContent();
    }

    [HttpGet("deleted")]
    [ProducesResponseType<ContactPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ContactPageResponse>> GetDeleted(
        [FromQuery] GetDeletedContactsQuery query,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(query, cancellationToken);
        return Ok(response);
    }

    [HttpPost("{contactId:guid}/restore")]
    [ProducesResponseType<ContactResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContactResponse>> Restore(
        Guid contactId,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new RestoreContactCommand(contactId),
            cancellationToken);
        return Ok(response);
    }
}
