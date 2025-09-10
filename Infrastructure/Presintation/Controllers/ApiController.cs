using System.Net;
using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]

    [ProducesResponseType(typeof(ErrorDetailes), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ErrorDetailes), (int)HttpStatusCode.InternalServerError)]
    [ProducesResponseType(typeof(ValidationErorrResponse), (int)HttpStatusCode.BadRequest)]
    public class ApiController : ControllerBase
    {
    }
}
