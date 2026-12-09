using MediatR;
using ProductAgent.Application.Commands;
using ProductAgent.Application.Interfaces;
using ProductAgent.Application.Mappers;
using ProductAgent.Domain;
using ProductAgent.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAgent.Application.Handlers
{
    public class DeleteProductByIdCommandHandler : IRequestHandler<DeleteProductByIdCommand, DeleteResponseDTO>
    {
        private readonly IProductRepository _productRepository;

        public DeleteProductByIdCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<DeleteResponseDTO> Handle(DeleteProductByIdCommand request, CancellationToken cancellationToken)
        {
            var result = await _productRepository.DeleteProductByIdAsync(request.id, cancellationToken);
            if (result)
            {
                return new DeleteResponseDTO(true, "Product deleted successfully.");
            }

            return new DeleteResponseDTO(false, "Unable to delete product.");
        }
    }
}
