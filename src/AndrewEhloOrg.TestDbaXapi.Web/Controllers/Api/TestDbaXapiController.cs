using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = AndrewEhloOrg.TestDbaXapi.Core.ModuleConstants.Security.Permissions;

namespace AndrewEhloOrg.TestDbaXapi.Web.Controllers.Api;

[Authorize]
[Route("api/test-dba-xapi")]
public class TestDbaXapiController : Controller
{
    // GET: api/test-dba-xapi
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
