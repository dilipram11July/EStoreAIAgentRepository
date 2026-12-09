using MediatR;
using Microsoft.AspNetCore.Http;
using ProductAgent.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAgent.Application.Commands
{
    public record UpdateProductByIdCommand(
        Guid Id,
        string ProductName,
        string ProductDescription,
        string BrandName,
        string Category,
        IFormFile? ImageFile,
        decimal Price,
        int Quantity
    ) : IRequest<ProductDTO>;
}
