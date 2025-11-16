using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Application.UserCases.Products;
using _365Architect.Demo.Presentation.Abstractions;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace _365Architect.Demo.Command.Presentation.Controllers.v1
{
    /// <summary>
    /// Controller version 1 for product apis
    /// </summary>
    [ApiVersion(1)]
    [Route("api/v{v:apiVersion}/products")]
    public class ProductController : ApiController
    {
        private readonly IMediator mediator;

        public ProductController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        /// <summary>
        /// Api version 1 for create product
        /// </summary>
        /// <param name="command">Request to create product</param>
        /// <returns>Action result</returns>
        [MapToApiVersion(1)]
        [HttpPost]
        public async Task<IActionResult> CreateProductV1(CreateProductCommand command)
        {
            var result = await mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result.Error);
        }

        /// <summary>
        /// Api version 1 for update product
        /// </summary>
        /// <param name="id">Id of product need to be updated</param>
        /// <param name="request">Request body contains content to update</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateProductV1(int id, [FromBody] UpdateProductCommand request)
        {
            request.Id = id;
            var result = await mediator.Send(request);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result.Error);
        }

        /// <summary>
        /// Api version 1 for delete product
        /// </summary>
        /// <param name="id">id of product</param>
        /// <returns>Action result</returns>
        [MapToApiVersion(1)]
        [HttpDelete]
        public async Task<IActionResult> DeleteProductV1(int id)
        {
            var command = new DeleteProductCommand()
            {
                Id = id,
            };
            var result = await mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result.Error);
        }


        /// <summary>
        /// Api version 1 for get product by id
        /// </summary>
        /// <param name="id">ID of product</param>
        /// <returns>Action result with product as data</returns>
        [MapToApiVersion(1)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductByIdV1(int id)
        {
            var query = new GetDetailProductQuery()
            {
                Id = id,
            };
            var result = await mediator.Send(query);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result.Error);
        }

        /// <summary>
        /// Api version 1 for get all products
        /// </summary>
        /// <returns>Action result with list of products as data</returns>
        [MapToApiVersion(1)]
        [HttpGet]
        public async Task<IActionResult> GetAllProductsV1()
        {
            var query = new GetAllProductQuery();
            var result = await mediator.Send(query);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result.Error);
        }
    }
}