using Microsoft.AspNetCore.Mvc;
using DS_WEB_API_2.Repositories;
using DS_WEB_API_2.Models.EntityFramework;
using Microsoft.EntityFrameworkCore; // Concurrency

namespace DS_WEB_API_2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LogicielsController : ControllerBase
{
    private readonly ILogicielRepository _repo;

    public LogicielsController(ILogicielRepository repo) => _repo = repo;

    // GET: api/Logiciels
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Logiciel>>> GetLogiciels()
    {
        var list = await _repo.GetAllAsync();
        return Ok(list); // Retour direct des entités
    }

    // GET: api/Logiciels/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Logiciel>> GetLogiciel(int id)
    {
        var logiciel = await _repo.GetByIdAsync(id);
        if (logiciel == null) return NotFound();
        return Ok(logiciel);
    }

    // GET: api/Logiciels/code/WOR19
    [HttpGet("code/{code}")]
    public async Task<ActionResult<Logiciel>> GetLogicielByCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length != 5)
            return BadRequest("Le code doit contenir exactement 5 caractères.");
        var normalized = code.Trim().ToUpperInvariant();
        var logiciel = await _repo.GetByCodeAsync(normalized);
        if (logiciel == null) return NotFound();
        return Ok(logiciel);
    }

    // POST: api/Logiciels
    [HttpPost]
    public async Task<ActionResult<Logiciel>> CreateLogiciel([FromBody] Logiciel logiciel)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (logiciel.Code.Length != 5) return BadRequest("Le code doit contenir exactement 5 caractères.");
        logiciel.Code = logiciel.Code.Trim().ToUpperInvariant();
        if (await _repo.CodeExistsAsync(logiciel.Code))
            return Conflict($"Un logiciel avec le code {logiciel.Code} existe déjà.");
        await _repo.AddAsync(logiciel);
        await _repo.SaveChangesAsync();
        return CreatedAtAction(nameof(GetLogiciel), new { id = logiciel.Id }, logiciel);
    }

    // PUT: api/Logiciels/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateLogiciel(int id, [FromBody] Logiciel logiciel)
    {
        if (id != logiciel.Id) return BadRequest("Id incohérent.");
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (logiciel.Code.Length != 5) return BadRequest("Le code doit contenir exactement 5 caractères.");
        logiciel.Code = logiciel.Code.Trim().ToUpperInvariant();
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return NotFound();
        if (!string.Equals(existing.Code, logiciel.Code, StringComparison.Ordinal))
        {
            if (await _repo.CodeExistsAsync(logiciel.Code, id))
                return Conflict($"Le code {logiciel.Code} est déjà utilisé par un autre logiciel.");
        }
        existing.Code = logiciel.Code;
        existing.Nom = logiciel.Nom;
        existing.DateEdition = logiciel.DateEdition;
        existing.Editeur = logiciel.Editeur;
        existing.OpenSource = logiciel.OpenSource;
        existing.PrixVente = logiciel.PrixVente;
        await _repo.UpdateAsync(existing);
        try
        {
            await _repo.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return StatusCode(StatusCodes.Status409Conflict, "Conflit lors de la mise à jour.");
        }
        return NoContent();
    }

    // DELETE: api/Logiciels/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteLogiciel(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return NotFound();
        await _repo.DeleteAsync(existing);
        await _repo.SaveChangesAsync();
        return NoContent();
    }
}
