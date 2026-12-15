using Agenda.Application.Contacts;
using FluentAssertions;

namespace Agenda.UnitTests.Application.Contacts;

public sealed class RestoreContactValidatorTests
{
    [Fact]
    public async Task Validate_rejects_an_empty_contact_id()
    {
        var result = await new RestoreContactValidator()
            .ValidateAsync(new RestoreContactCommand(Guid.Empty));

        result.IsValid.Should().BeFalse();
    }
}
