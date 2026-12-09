using MediatR;
using ProductAgent.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAgent.Application.Commands
{
    public record DeleteProductByIdCommand(Guid id) :IRequest<DeleteResponseDTO>
    { }
}
