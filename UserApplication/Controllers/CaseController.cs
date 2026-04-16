using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserApplication.Models;
using UserApplication.Models.Case;

namespace UserApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseController : ControllerBase
    {
        private ICaseRepository _caseRepo;

        public CaseController(ICaseRepository caseRepo)
        {
            _caseRepo = caseRepo;
        }

        [HttpGet("lastid")]
        public async Task<IActionResult> GetLastCaseId()
        {
            var lastId = await _caseRepo.GetLastCaseIdAsync();
            return Ok(lastId);
        }
        [HttpGet]
        public async Task<IActionResult> Getall()
        {
            return Ok(await _caseRepo.Getall());
        }
       
        [HttpGet("{caseid}")]
        public async Task<IActionResult> GetallById(int caseid)
        {
            return Ok(await _caseRepo.GetAllById(caseid));
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CaseModel user)
        {
            var result = await _caseRepo.AddCaseDetails(user);

            return result ? NoContent() : NotFound();

        }

        [HttpPut("{caseid}")]
        public async Task<IActionResult> Update(int caseid, CaseModel user)
        {
            var result = await _caseRepo.UpdateCaseDetails(caseid = user.Caseid, user);

            return result ? NoContent() : NotFound();
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int caseid)
        {
            var result = await _caseRepo.DeleteCaseDetails(caseid);

            return result ? NoContent() : NotFound();
        }



    }
}
