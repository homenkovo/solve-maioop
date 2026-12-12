using Microsoft.AspNetCore.Mvc;
using Shop.Bll.Entities;
using Shop.Bll.Services;
using Shop.Uil.Dtos;

namespace Shop.Uil.Controllers;

/// <summary>
/// Controller of trading network goods
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class GoodsController : ControllerBase
{
    private readonly IService<GoodBlo> _goodService;

    /// <summary>
    /// Constructor
    /// </summary>
    public GoodsController(IService<GoodBlo> goodService)
    {
        _goodService = goodService;
    }

    /// <summary>
    /// Get all goods
    /// </summary>
    /// <returns>IEnumerable of goods</returns>
    /// <response code="200">Ok</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GoodResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<GoodResponseDto>> GetAll()
    {
        var goods = _goodService.GetAll();
        var response = goods.Select(s => new GoodResponseDto(s.Id, s.Name, s.Code));
        return Ok(response);
    }

    /// <summary>
    /// Get good by id
    /// </summary>
    /// <param name="id">Identifier of good</param>
    /// <response code="200">Ok</response>
    /// <response code="404">Not Found</response>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(GoodResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<GoodResponseDto> GetById(long id)
    {
        var good = _goodService.GetById(id);
        if (good is null)
            return NotFound($"Good with ID {id} not found.");

        return Ok(new GoodResponseDto(good.Id, good.Name, good.Code));
    }

    /// <summary>
    /// Create good
    /// </summary>
    /// <param name="dto">Good data</param>
    /// <response code="201">Created</response>
    /// <response code="400">Bad Request</response>
    [HttpPost]
    [ProducesResponseType(typeof(GoodResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<GoodResponseDto> Create([FromBody] GoodUpsertDto dto)
    {
        try
        {
            var goodBlo = new GoodBlo(dto.Name, dto.Code);
            var created = _goodService.Add(goodBlo);

            var response = new GoodResponseDto(created.Id, created.Name, created.Code);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Update good data
    /// </summary>
    /// <param name="id">Identifier of good</param>
    /// <param name="dto">New data</param>
    /// <response code="204">No Content</response>
    /// <response code="400">Bad Request</response>
    /// <response code="404">Not Found</response>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(long id, [FromBody] GoodUpsertDto dto)
    {
        try
        {
            var existing = _goodService.GetById(id);
            if (existing is null)
                return NotFound();

            existing.Name = dto.Name;
            existing.Code = dto.Code;
            _goodService.Update(existing);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Delete good
    /// </summary>
    /// <param name="id">Identifier of good</param>
    /// <response code="204">No Content</response>
    /// <response code="404">Not Found</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(long id)
    {
        var deleted = _goodService.Delete(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
