using EduHome.DTOS.Category;
using EduHome.Services.Implaments;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Writers;
using System.Threading.Tasks;

namespace EduHome.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService services)
        {
            _service = services;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateDTO dto)
        {
            var result = await _service.CreatAsync(dto);

            return result ? StatusCode(201, "created succesful") : BadRequest();
        }

        [HttpDelete]

        public async Task<IActionResult> Remove(Guid id)
        {
            var result = await _service.RemoveAsync(id);

            return result ? StatusCode(204,"Remove succesful") : BadRequest(); 
        }

        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return StatusCode(200, result);
        }

        [HttpPatch]
        public async Task<IActionResult> Update(Guid id,CategoryUpdateDTO dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            return result ? StatusCode(200, "Update succesfull") : BadRequest();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetById(id);
            return StatusCode(200, result);
        }


        [HttpPatch("toggle/{id}")]
        public async Task<IActionResult> Toggle(Guid id)
        {
            var result = await _service.ToggleAsync(id);

            return result ? StatusCode(200, "Toggle succesfull") : BadRequest();
        }

    }
}
