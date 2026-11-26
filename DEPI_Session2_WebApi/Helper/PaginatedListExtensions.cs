using AutoMapper;
using DEPI_Session2_WebApi.Results;

namespace DEPI_Session2_WebApi.Helper
{
    public static class PaginatedListExtensions
    {
        // map PaginatedList<Entity> => PaginatedList<Dto> and keep the paging info
        public static PaginatedList<TDto> MapTo<TEntity, TDto>(this PaginatedList<TEntity> source, IMapper mapper)
            => new PaginatedList<TDto>
            {
                PageNumber = source.PageNumber,
                PageSize = source.PageSize,
                TotalRecords = source.TotalRecords,
                Data = mapper.Map<IEnumerable<TDto>>(source.Data)
            };
    }
}
