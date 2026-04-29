using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.services;
using training.a.medic.exam.api.src.validators;

namespace training.a.medic.exam.api.src.controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class TestsController : ControllerBase
{
    private readonly ITestService _service;

    public TestsController(ITestService service)
    {
        _service = service;
    }

    /// <summary>
    /// Create a new test (saved as draft).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TestDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateTestDto dto)
    {
        var (isValid, errorMessage) = TestValidator.ValidateCreate(dto);
        if (!isValid)
            return BadRequest(new { error = errorMessage });

        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// List all tests with optional status filter and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TestListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll([FromQuery] TestQueryParams queryParams)
    {
        var (isValid, errorMessage) = TestValidator.ValidateQuery(queryParams);
        if (!isValid)
            return BadRequest(new { error = errorMessage });

        var result = await _service.GetAllAsync(queryParams);
        return Ok(result);
    }

    /// <summary>
    /// Get full details of a single test by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TestDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result is null)
            return NotFound(new { error = $"Test with ID {id} was not found." });

        return Ok(result);
    }

    /// <summary>
    /// Update a test — reorder questions, change title/description, publish or revert to draft.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TestDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTestDto dto)
    {
        var (isValid, errorMessage) = TestValidator.ValidateUpdate(dto);
        if (!isValid)
            return BadRequest(new { error = errorMessage });

        var result = await _service.UpdateAsync(id, dto);
        if (result is null)
            return NotFound(new { error = $"Test with ID {id} was not found." });

        return Ok(result);
    }

    /// <summary>
    /// Delete a test by ID.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { error = $"Test with ID {id} was not found." });

        return NoContent();
    }
}
