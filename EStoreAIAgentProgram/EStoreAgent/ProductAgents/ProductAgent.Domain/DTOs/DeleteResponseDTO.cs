using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAgent.Domain.DTOs
{
    public record DeleteResponseDTO(bool Success, string Message)
    {
    }
}
