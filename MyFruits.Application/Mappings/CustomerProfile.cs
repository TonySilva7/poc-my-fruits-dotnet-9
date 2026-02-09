using AutoMapper;
using MyFruits.Application.DTOs;
using MyFruits.Domain.Entities;
using MyFruits.Domain.ValueObjects;

namespace MyFruits.Application.Mappings;

public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<Customer, CustomerDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Address));

        CreateMap<CreateCustomerRequest, Customer>()
            .ConstructUsing(src => new Customer(src.Name, Email.From(src.Email)));

        CreateMap<UpdateCustomerRequest, Customer>()
            .ConstructUsing(src => new Customer(src.Name, Email.From(src.Email))
            {
                // Ensure Id is preserved when mapping updates
                // The domain aggregate exposes setters privately to keep invariants.
                // Id will be overridden by the update service.
            });
    }
}
