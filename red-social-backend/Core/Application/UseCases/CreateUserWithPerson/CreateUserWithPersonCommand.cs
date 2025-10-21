using Core.Application.DTOs;
using MediatR;
namespace Core.Application.UseCases.CreateUserWithPerson
{
    public class CreateUserWithPersonCommand : IRequest<Guid>
    {
        public CreateUserWithPersonDto Data { get; init; }

        public CreateUserWithPersonCommand(CreateUserWithPersonDto data)
        {
            Data = data;
        }
    }
}