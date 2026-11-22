using FluentValidation;

namespace Infrastructure.Shared.Dto.Person.Validator;

public class PersonValidator : AbstractValidator<PersonRequestDto>
{
	public PersonValidator()
	{
        RuleFor(person => person.Name).NotEmpty().WithMessage("Please specify a name");
        //RuleFor(person => person.PersonTypeId).NotEmpty().WithMessage("Please specify a PersonTypeId");
        RuleFor(person => person.UserId).NotEmpty().WithMessage("Please specify a UserId");
        //RuleFor(person => person.Gender).NotEmpty().WithMessage("Please specify a Gender");
        //RuleFor(person => person.CityId).NotEmpty().WithMessage("Please specify a CityId");
        //RuleFor(person => person.IsActive).NotEmpty().WithMessage("Please specify a IsActive");


    }
}
// https://docs.fluentvalidation.net/en/latest/