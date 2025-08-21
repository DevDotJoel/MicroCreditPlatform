using Microsoft.AspNetCore.Mvc;
using MicroCreditPlatform.Application.Common.Contracts;
using MicroCreditPlatform.Application.CreditApplications.Models;

namespace MicroCreditPlatform.API.Controllers;

[Route("api/[controller]")]
public class CreditApplicationsController : ApiController
{
    private readonly ICreditApplicationService _creditApplicationService;
    
    public CreditApplicationsController(ICreditApplicationService creditApplicationService)
    {
        _creditApplicationService = creditApplicationService;
    }
    
    [HttpPost]
    public async Task<ActionResult<CreditApplicationResponse>> ApplyForCredit([FromBody] CreditApplicationRequest request)
    {
        var result = await _creditApplicationService.ApplyForCreditAsync(request);
        
        return result.Match(
            Ok,
            Problem
        );
    }
    

}
