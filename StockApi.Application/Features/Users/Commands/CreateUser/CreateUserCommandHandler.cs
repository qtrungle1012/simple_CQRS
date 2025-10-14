using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StockApi.Application.Common.Exceptions;
using StockApi.Application.Common.Mappings;
using StockApi.Application.Features.Users.DTOs;
using StockApi.Application.Interfaces.Security;
using StockApi.Domain.Entities;
using StockApi.Domain.Events;
using StockApi.Domain.Interfaces;

namespace StockApi.Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IMediator _mediator;
        public CreateUserCommandHandler(IUserRepository userRepository, IMapper mapper, IPasswordHasher passwordHasher, IMediator mediator)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _mediator = mediator;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
             try
             {
                var user = new User();
                user.MapFromCreateCommand(request);
                user.Password = _passwordHasher.HashPassword(user.Password); // băm mkhau
                
                await _userRepository.CreateAsync(user);
                var userDto = _mapper.Map<UserDto>(user);

                await _mediator.Publish(new UserRegisteredEvent(user.Id, user.Email)); // Domain Events + MediatR Notifications

                return userDto;
             }
             catch (DbUpdateException ex)
            {
                var innerMessage = ex.InnerException?.Message ?? string.Empty;

                if (innerMessage.Contains("IX_User_Email"))
                    throw new ApiException(ErrorCode.EMAIL_EXIST);

                if (innerMessage.Contains("IX_User_Username"))
                    throw new ApiException(ErrorCode.USERNAME_EXIST);

                throw new ApiException(ErrorCode.DUPLICATE_RESOURCE, innerMessage);
             }
        }
    }
}