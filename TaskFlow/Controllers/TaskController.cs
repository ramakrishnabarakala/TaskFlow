using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Repositories;
using TaskFlow.API.DTOs;
using TaskFlow.API.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;

namespace TaskFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]   // ✅ CORRECT PLACE
    public class TaskController : ControllerBase
    {
        private readonly ITaskRepository _repository;
        private readonly IMapper _mapper;

        public TaskController(ITaskRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _repository.GetAllAsync();
            var result = _mapper.Map<IEnumerable<TaskDto>>(tasks);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _repository.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            var result = _mapper.Map<TaskDto>(task);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskDto dto)
        {
            var task = _mapper.Map<TaskItem>(dto);
            var createdTask = await _repository.AddAsync(task);
            var result = _mapper.Map<TaskDto>(createdTask);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateTaskDto dto)
        {
            var existingTask = await _repository.GetByIdAsync(id);

            if (existingTask == null)
                return NotFound();

            _mapper.Map(dto, existingTask);

            var updatedTask = await _repository.UpdateAsync(existingTask);
            var result = _mapper.Map<TaskDto>(updatedTask);

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return Ok();
        }
    }
}