using SmartLabeler.Shared.Responses.PaginationResponses;

namespace SmartLabeler.Shared.Helpers.PaginationHelper;

public static class PaginationHelper
{
    public static PagedResponse<IEnumerable<T>> CreatePagedResponse<T>(IEnumerable<T> pagedData, int pageNumber, int pageSize, int totalRecords)
    {
        return new PagedResponse<IEnumerable<T>>(pagedData, pageNumber, pageSize, totalRecords);
    }
}
