using AutoMapper;

namespace IdentityServer4.NHibernate.Mappings.Entities
{
    /// <summary>
    /// Entity to model mapping (and vice-versa) for persisted grants.
    /// </summary>
    internal class PersistedGrantStoreMappingProfile : Profile
    {
        public PersistedGrantStoreMappingProfile()
        {
            CreateMap<NHibernate.Entities.PersistedGrant, Models.PersistedGrant>(MemberList.Destination)
                .ForMember(dest => dest.Key, map => map.MapFrom(src => src.ID))
                .ReverseMap()
                    .ForMember(dest => dest.ID, map => map.MapFrom(src => src.Key));
        }
    }
}