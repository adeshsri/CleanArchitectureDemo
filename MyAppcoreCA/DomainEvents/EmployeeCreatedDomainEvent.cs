using MyAppcoreCA.Entities;
using MyAppcoreCA.Primitives;

namespace MyAppcoreCA.DomainEvents
{
    public record  EmployeeCreatedDomainEvent(Guid Id,EmployeeEntity EmployeeEntity):DominEvent(Id);
    
}
