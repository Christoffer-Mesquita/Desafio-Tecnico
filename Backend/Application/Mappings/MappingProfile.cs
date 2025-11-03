using AutoMapper;
using Backend.Application.DTOs;
using Backend.Core.Entities;

namespace Backend.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mapeamentos para Projeto
        CreateMap<Projeto, ProjetoDto>()
            .ForMember(dest => dest.DataCriacao, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.TotalTarefas, opt => opt.MapFrom(src => src.Tarefas.Count))
            .ForMember(dest => dest.TarefasConcluidas, opt => opt.MapFrom(src => src.Tarefas.Count(t => t.Status == "Concluida")));
        
        CreateMap<CreateProjetoDto, Projeto>();
        CreateMap<UpdateProjetoDto, Projeto>();

        // Mapeamentos para Tarefa
        CreateMap<Tarefa, TarefaDto>()
            .ForMember(dest => dest.ProjetoNome, opt => opt.MapFrom(src => src.Projeto != null ? src.Projeto.Nome : null))
            .ForMember(dest => dest.EstaVencida, opt => opt.MapFrom(src => 
                src.DataPrazo.HasValue && 
                src.Status != "Concluida" && 
                src.DataPrazo.Value < DateTime.UtcNow));
        
        CreateMap<CreateTarefaDto, Tarefa>();
        CreateMap<UpdateTarefaDto, Tarefa>();
    }
}
