using Agenda.Api.Models;
using Agenda.Application.Contacts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/contacts")]
public sealed class UpdateContactController(ISender sender) : ControllerBase
{
    [HttpPut("{contactId:guid}")]
    [ProducesResponseType<ContactResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContactResponse>> Update(
        Guid contactId,
        ContactWriteRequest request,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new UpdateContactCommand(
                contactId,
                request.Name,
                request.Emails,
                request.Phones),
            cancellationToken);
        return Ok(response);
    }
}
