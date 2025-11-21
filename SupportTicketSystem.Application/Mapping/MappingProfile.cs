using AutoMapper;
using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Mapping;

/// <summary>
/// AutoMapper profile for entity to DTO mappings
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Ticket, TicketDto>();
        // TODO: Add more mappings as needed
    }
}

