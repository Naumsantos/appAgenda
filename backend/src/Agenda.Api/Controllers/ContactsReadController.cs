using Agenda.Application.Contacts;
using Agenda.Application.Contacts.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/contacts")]
public sealed class ContactsReadController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ContactPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ContactPageResponse>> GetPage(
        [FromQuery] GetContactsQuery query,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{contactId:guid}")]
    [ProducesResponseType<ContactResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContactResponse>> GetById(
        Guid contactId,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new GetContactByIdQuery(contactId),
            cancellationToken);
        return Ok(response);
    }
}
