using AutoMapper;
using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Domain.Aggregates;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Mapping;

/// <summary>
/// AutoMapper profile for Application layer mappings
/// </summary>
public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        // Map TicketAggregate to TicketDto
        CreateMap<TicketAggregate, TicketDto>()
            .ForMember(dest => dest.TicketId, opt => opt.MapFrom(src => src.Ticket.Id.Value))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Ticket.Title.Value))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Ticket.Description.Value))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Ticket.Priority.Value))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Ticket.Status.Value))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Ticket.Category.Value))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.Ticket.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.Ticket.UpdatedAt))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Ticket.CreatedBy.Value))
            .ForMember(dest => dest.AssignedTo, opt => opt.MapFrom(src => src.Ticket.AssignedTo != null ? src.Ticket.AssignedTo.Value : (Guid?)null))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments));

        // Map TicketComment to TicketCommentDto
        CreateMap<TicketComment, TicketCommentDto>()
            .ForMember(dest => dest.CommentId, opt => opt.MapFrom(src => src.CommentId))
            .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.Message))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy.Value));
    }
}

