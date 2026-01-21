using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Presentation.Validation.Models.Analyst;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AnalystController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AnalystModelValidator _validator;

    public AnalystController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _validator = new AnalystModelValidator();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AnalystDTO>>> GetAll()
    {
        var analysts = await _unitOfWork.Analyst.GetAllAsync();
        return Ok(analysts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AnalystDTO>> GetById(int id)
    {
        var analyst = await _unitOfWork.Analyst.GetByIdAsync(id);
        if (analyst == null)
            return NotFound();

        return Ok(analyst);
    }

    [HttpPost]
    public async Task<ActionResult<AnalystDTO>> Create(AnalystDTO analystDto)
    {
        var validationResult = await _validator.ValidateAsync(analystDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        analystDto.CreatedDate = DateTime.UtcNow;
        analystDto.UpdatedAt = DateTime.UtcNow;

        var analyst = await _unitOfWork.Analyst.AddAsync(analystDto);
        return CreatedAtAction(nameof(GetById), new { id = analyst.Id }, analyst);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AnalystDTO>> Update(int id, AnalystDTO analystDto)
    {
        if (id != analystDto.Id)
            return BadRequest();

        var validationResult = await _validator.ValidateAsync(analystDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var existingAnalyst = await _unitOfWork.Analyst.GetByIdAsync(id);
        if (existingAnalyst == null)
            return NotFound();

        analystDto.UpdatedAt = DateTime.UtcNow;
        var analyst = await _unitOfWork.Analyst.UpdateAsync(analystDto);
        return Ok(analyst);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var analyst = await _unitOfWork.Analyst.GetByIdAsync(id);
        if (analyst == null)
            return NotFound();

        await _unitOfWork.Analyst.DeleteAsync(id);
        return NoContent();
    }
} 