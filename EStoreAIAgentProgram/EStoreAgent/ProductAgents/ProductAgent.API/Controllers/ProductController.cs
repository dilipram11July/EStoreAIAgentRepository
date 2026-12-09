using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductAgent.Application.Commands;

namespace ProductAgent.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpGet]
        [Route("ListProduct")]
        public async Task<IActionResult> ListProduct(CancellationToken cancellationToken)
        {
            var products = await _mediator.Send(new ProductAgent.Application.Queries.ListAllProductQuery(), cancellationToken);
            return Ok(products);
        }

        [HttpGet]
        [Route("GetProductById/{id:guid}")]
        public async Task<IActionResult> GetProductById(Guid id, CancellationToken cancellationToken)
        {
            var product = await _mediator.Send(new ProductAgent.Application.Queries.GetProductByIdQuery(id), cancellationToken);
            return Ok(product);
        }

        [HttpPost("CreateProduct")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductCommand productcommand, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(productcommand, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpDelete]
        [Route("DeleteProductById/{id:guid}")]
        public async Task<IActionResult> DeleteProductById(Guid id,CancellationToken cancellationToken)
        {
            var command = new DeleteProductByIdCommand(id);
            var result = await _mediator.Send(command,cancellationToken);
            return Ok(result);
        }


        [HttpPost("UpdateProduct")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProduct([FromForm] UpdateProductByIdCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }

    }
}
