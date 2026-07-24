namespace PruebaVentusUlisesGlz.Application.Helpers;

public static class PaginationHelper
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;
    public static int NormalizePageNumber(int pageNumber)
    {
        if (pageNumber < 1)
            return 1;
        return pageNumber;
    }
    public static int NormalizePageSize(int pageSize)
    {
        if (pageSize < 1)
            return DefaultPageSize;
        if (pageSize > MaxPageSize)
            return MaxPageSize;
        return pageSize;
    }
    public static int CalculateTotalPages(int totalCount, int pageSize)
    {
        if (totalCount == 0)
            return 0;
        return (int)Math.Ceiling(totalCount / (double)pageSize);
    }
}
