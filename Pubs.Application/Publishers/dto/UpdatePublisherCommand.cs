using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Application.Publishers.dto
{
    public record UpdatePublisherCommand(string Id, string Name, string? City, string? Country);
}
