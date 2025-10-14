using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockApi.Application.Common.Exceptions;
using StockApi.Application.Features.Auth.Commands.Login;
using StockApi.Application.Features.Auth.DTOs;
using StockApi.WebApi.Contracts.Common;

namespace StockApi.WebApi.Controllers.v2
{
    [Route("api/v{version:apiVersion}/auth")]
    [ApiController]
    [ApiVersion("2.0")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand request)
        {

            var tokenResponse = await _mediator.Send(request);
            var response = new ApiResponse<TokenResponse>(ErrorCode.SUCCESS.Code, tokenResponse);
            return Ok(response);

        }
    }
}