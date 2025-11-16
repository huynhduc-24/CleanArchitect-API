using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Application.UserCases.Categories;
using _365Architect.Demo.Presentation.Abstractions;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace _365Architect.Demo.Command.Presentation.Controllers.v1
{
    /// <summary>
    /// Controller version 1 for category apis
    /// </summary>
    [ApiVersion(1)]
    [Route("api/v{v:apiVersion}/categories")]
    public class CategoryController : ApiController
    {
        private readonly IMediator mediator;

        public CategoryController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        /// <summary>
        /// Api version 1 for create category
        /// </summary>
        /// <param name="command">Request to create category</param>
        /// <returns>Action result</returns>
        [MapToApiVersion(1)]
        [HttpPost]
        public async Task<IActionResult> CreateCategoryV1(CreateCategoryCommand command)
        {
            var result = await mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result.Error);
        }

        /// <summary>
        /// Api version 1 for update category
        /// </summary>
        /// <param name="id">Id of category need to be updated</param>
        /// <param name="request">Request body contains content to update</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateCategoryV1(int id, [FromBody] UpdateCategoryCommand request)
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
        /// Api version 1 for delete category
        /// </summary>
        /// <param name="id">id of category</param>
        /// <returns>Action result</returns>
        [MapToApiVersion(1)]
        [HttpDelete]
        public async Task<IActionResult> DeleteCategoryV1(int id)
        {
            var command = new DeleteCategoryCommand()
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
        /// Api version 1 for get category by id
        /// </summary>
        /// <param name="id">ID of category</param>
        /// <returns>Action result with category as data</returns>
        [MapToApiVersion(1)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryByIdV1(int id)
        {
            var query = new GetDetailCategoryQuery()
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
        /// Api version 1 for get all categories
        /// </summary>
        /// <returns>Action result with list of categories as data</returns>
        [MapToApiVersion(1)]
        [HttpGet]
        public async Task<IActionResult> GetAllCategoriesV1()
        {
            var query = new GetAllCategoryQuery();
            var result = await mediator.Send(query);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result.Error);
        }
    }
}