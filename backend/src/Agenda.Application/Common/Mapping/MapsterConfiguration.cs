using Mapster;
using Agenda.Application.Contacts;
using Agenda.Domain.Contacts;

namespace Agenda.Application.Common.Mapping;

public static class MapsterConfiguration
{
    public static TypeAdapterConfig Create()
    {
        var config = new TypeAdapterConfig();
        config.Default.NameMatchingStrategy(NameMatchingStrategy.Flexible);
        config.NewConfig<Contact, ContactResponse>()
            .Map(destination => destination.Emails, source =>
                source.Emails
                    .Where(email => email.IsActive)
                    .Select(email => email.NormalizedEmail)
                    .ToArray())
            .Map(destination => destination.Phones, source =>
                source.Phones
                    .Where(phone => phone.IsActive)
                    .Select(phone => phone.Digits)
                    .ToArray());
        return config;
    }
}
