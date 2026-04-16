using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using UserApplication.Models.Source;
using UserApplication.Models.State;

namespace UserApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IStateRepository _stateRepo;

        public StateController(IStateRepository _stateRepo)
        {
            this._stateRepo = _stateRepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _stateRepo.GetAllAsync());
        }
    }
}



