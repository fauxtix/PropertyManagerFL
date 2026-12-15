using AutoMapper;
using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.Core.Entities;

namespace PropertyManagerFL.Application.Mappings
{
    public class DisputaMappingProfile : Profile
    {
        public DisputaMappingProfile()
        {
            CreateMap<Disputa, DisputaVM>().ReverseMap();
            CreateMap<DisputaPasso, DisputaPassoVM>().ReverseMap();
            CreateMap<LitigioCategoria, LitigioCategoriaVM>().ReverseMap();
            CreateMap<LitigioResumo, LitigioResumoVM>().ReverseMap();
            CreateMap<DisputaAcao, DisputaAcaoVM>().ReverseMap();
            CreateMap<DisputaDocumento, DisputaDocumentoVM>().ReverseMap();
        }
    }
}
