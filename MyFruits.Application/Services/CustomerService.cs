using AutoMapper;
using MyFruits.Application.DTOs;
using MyFruits.Application.Exceptions;
using MyFruits.Application.Interfaces;
using MyFruits.Domain.Entities;
using MyFruits.Domain.Repositories;
using MyFruits.Domain.ValueObjects;

namespace MyFruits.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CustomerService(ICustomerRepository customerRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _customerRepository.ListAsync(cancellationToken: cancellationToken);
        return _mapper.Map<IEnumerable<CustomerDto>>(customers);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _customerRepository.ExistsByEmailAsync(request.Email, cancellationToken);
        if (exists)
        {
            throw new ValidationException("Email already exists",
                new Dictionary<string, string[]> { { nameof(request.Email), new[] { "Email is already registered." } } });
        }

        var newCustomer = new Customer(request.Name, Email.From(request.Email));

        await _customerRepository.AddAsync(newCustomer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CustomerDto>(newCustomer);
    }

    public async Task<CustomerDto> UpdateAsync(UpdateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken)
                       ?? throw new NotFoundException(nameof(Customer), request.Id);

        if (customer.Email.Address != request.Email &&
            await _customerRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            throw new ValidationException("Email already exists",
                new Dictionary<string, string[]> { { nameof(request.Email), new[] { "Email is already registered." } } });
        }

        customer.UpdateName(request.Name);
        customer.UpdateEmail(Email.From(request.Email));

        _customerRepository.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException(nameof(Customer), id);

        _customerRepository.Remove(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
