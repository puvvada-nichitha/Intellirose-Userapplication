using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserApplication.Models;
using UserApplication.Models.Service;

namespace UserApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceRepository _serviceRepo;
        public ServiceController(IServiceRepository servicerepo) {
            _serviceRepo = servicerepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _serviceRepo.GetAllAsync());
        }
        [HttpGet("{Serviceid}")]
        public async Task<IActionResult> GetById(int Serviceid)
        {
            return Ok(await _serviceRepo.GetByIdAsync(Serviceid));
        }
        [HttpPost]
        public async Task<IActionResult> Create(ServiceModel service)
        {
            var result = await _serviceRepo.AddServiceAsync(service);
            return result ?NoContent():NotFound();
        }
        [HttpPut("{serviceid}")]
        public async Task<IActionResult> Update( int serviceid,ServiceModel service)
        {
            var result = await _serviceRepo.UpdateServiceAsync(serviceid,service);
            return result ? NoContent() : NotFound();
        }
        [HttpDelete("{Serviceid}")]
        public async Task<IActionResult> Delete(int serviceid)
        {
            var result = await _serviceRepo.DeleteServiceAsync(serviceid);
            return result ? NoContent() : NotFound();
        }
    }
}
