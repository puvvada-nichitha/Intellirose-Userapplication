using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserApplication.Models;
using UserApplication.Models.Source;

namespace UserApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SourceController : ControllerBase
    {
        private readonly ISourceRepository _sourceRepo;

        public SourceController(ISourceRepository sourceRepo)
        {
            _sourceRepo = sourceRepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sourceRepo.GetAllAsync());
        }
        [HttpGet("{sourceid}")]
        public async Task<IActionResult> GetAllbyid(int sourceid)
        {
            return Ok(await _sourceRepo.GetByIdAsync(sourceid));
        }
        [HttpPost]
        public async Task<IActionResult> Create(SourceModel source)
        {
            var result= await _sourceRepo.AddSourceAsync(source);
            return result ? NoContent() : NotFound();
        }
        [HttpPut("{sourceid}")]
        public async Task<IActionResult> Update(int sourceid,SourceModel source)
        {
            var result = await _sourceRepo.UpdateSourceAsync(sourceid, source);
            return result ? NoContent() : NotFound();
        }
        [HttpDelete("{sourceid}")]
        public async Task<IActionResult> Delete(int sourceid)
        {
            var result = await _sourceRepo.DeleteSourceAsync(sourceid);
            return result ? NoContent() : NotFound();
        }


    }
}
