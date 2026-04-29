using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.services;
using training.a.medic.exam.api.src.validators;

namespace training.a.medic.exam.api.src.controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionService _service;

    public QuestionsController(IQuestionService service)
    {
        _service = service;
    }

    /// <summary>
    /// List all approved questions with pagination, filtering, and keyword search.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<QuestionListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll([FromQuery] QuestionQueryParams queryParams)
    {
        var (isValid, errorMessage) = QuestionQueryValidator.Validate(queryParams);
        if (!isValid)
            return BadRequest(new { error = errorMessage });

        var result = await _service.GetAllAsync(queryParams);
        return Ok(result);
    }

    /// <summary>
    /// Get full details of a single approved question by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(QuestionDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var question = await _service.GetByIdAsync(id);
        if (question is null)
            return NotFound(new { error = $"Question with ID {id} was not found." });

        return Ok(question);
    }
}
