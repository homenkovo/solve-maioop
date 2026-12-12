using Microsoft.AspNetCore.Mvc;
using Shop.Bll.Entities;
using Shop.Bll.Services;
using Shop.Uil.Dtos;

namespace Shop.Uil.Controllers;

/// <summary>
/// Controller of trading network clients
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientsController : ControllerBase
{
    private readonly IService<ClientBlo> _clientService;

    /// <summary>
    /// Constructor
    /// </summary>
    public ClientsController(IService<ClientBlo> clientService)
    {
        _clientService = clientService;
    }

    /// <summary>
    /// Get all clients
    /// </summary>
    /// <returns>IEnumerable of clients</returns>
    /// <response code="200">Ok</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClientResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ClientResponseDto>> GetAll()
    {
        var clients = _clientService.GetAll();
        var response = clients.Select(s => new ClientResponseDto(s.Id, s.FirstName, s.LastName, s.Patronymic, s.Birthday));
        return Ok(response);
    }

    /// <summary>
    /// Get client by id
    /// </summary>
    /// <param name="id">Identifier of client</param>
    /// <response code="200">Ok</response>
    /// <response code="404">Not Found</response>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ClientResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ClientResponseDto> GetById(long id)
    {
        var client = _clientService.GetById(id);
        if (client is null)
            return NotFound($"Client with ID {id} not found.");

        return Ok(new ClientResponseDto(client.Id, client.FirstName, client.LastName, client.Patronymic, client.Birthday));
    }

    /// <summary>
    /// Create client
    /// </summary>
    /// <param name="dto">Client data</param>
    /// <response code="201">Created</response>
    /// <response code="400">Bad Request</response>
    [HttpPost]
    [ProducesResponseType(typeof(ClientResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ClientResponseDto> Create([FromBody] ClientUpsertDto dto)
    {
        try
        {
            var clientBlo = new ClientBlo(dto.FirstName, dto.LastName, dto.Patronymic, dto.Birthday);
            var created = _clientService.Add(clientBlo);

            var response = new ClientResponseDto(created.Id, created.FirstName, created.LastName, created.Patronymic, created.Birthday);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Update client data
    /// </summary>
    /// <param name="id">Identifier of client</param>
    /// <param name="dto">New data</param>
    /// <response code="204">No Content</response>
    /// <response code="400">Bad Request</response>
    /// <response code="404">Not Found</response>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(long id, [FromBody] ClientUpsertDto dto)
    {
        try
        {
            var existing = _clientService.GetById(id);
            if (existing is null)
                return NotFound();

	    existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.Patronymic = dto.Patronymic;
	    existing.Birthday = dto.Birthday;
            _clientService.Update(existing);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Delete client
    /// </summary>
    /// <param name="id">Identifier of client</param>
    /// <response code="204">No Content</response>
    /// <response code="404">Not Found</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(long id)
    {
        var deleted = _clientService.Delete(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
