using Microsoft.AspNetCore.Mvc;
using Shop.Bll.Entities;
using Shop.Bll.Services;
using Shop.Uil.Dtos;

namespace Shop.Uil.Controllers;

/// <summary>
/// Controller of trading network shops
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ShopsController : ControllerBase
{
    private readonly IService<ShopBlo> _shopService;

    /// <summary>
    /// Constructor
    /// </summary>
    public ShopsController(IService<ShopBlo> shopService)
    {
        _shopService = shopService;
    }

    /// <summary>
    /// Get all shops
    /// </summary>
    /// <returns>IEnumerable of shops</returns>
    /// <response code="200">Ok</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ShopResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ShopResponseDto>> GetAll()
    {
        var shops = _shopService.GetAll();
        var response = shops.Select(s => new ShopResponseDto(s.Id, s.Name, s.Code));
        return Ok(response);
    }

    /// <summary>
    /// Get shop by id
    /// </summary>
    /// <param name="id">Identifier of shop</param>
    /// <response code="200">Ok</response>
    /// <response code="404">Not Found</response>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ShopResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ShopResponseDto> GetById(long id)
    {
        var shop = _shopService.GetById(id);
        if (shop is null)
            return NotFound($"Shop with ID {id} not found.");

        return Ok(new ShopResponseDto(shop.Id, shop.Name, shop.Code));
    }

    /// <summary>
    /// Create shop
    /// </summary>
    /// <param name="dto">Shop data</param>
    /// <response code="201">Created</response>
    /// <response code="400">Bad Request</response>
    [HttpPost]
    [ProducesResponseType(typeof(ShopResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ShopResponseDto> Create([FromBody] ShopUpsertDto dto)
    {
        try
        {
            var shopBlo = new ShopBlo(dto.Name, dto.Code);
            var created = _shopService.Add(shopBlo);

            var response = new ShopResponseDto(created.Id, created.Name, created.Code);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Update shop data
    /// </summary>
    /// <param name="id">Identifier of shop</param>
    /// <param name="dto">New data</param>
    /// <response code="204">No Content</response>
    /// <response code="400">Bad Request</response>
    /// <response code="404">Not Found</response>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(long id, [FromBody] ShopUpsertDto dto)
    {
        try
        {
            var existing = _shopService.GetById(id);
            if (existing is null)
                return NotFound();

            existing.Name = dto.Name;
            existing.Code = dto.Code;
            _shopService.Update(existing);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Delete shop
    /// </summary>
    /// <param name="id">Identifier of shop</param>
    /// <response code="204">No Content</response>
    /// <response code="404">Not Found</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(long id)
    {
        var deleted = _shopService.Delete(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
