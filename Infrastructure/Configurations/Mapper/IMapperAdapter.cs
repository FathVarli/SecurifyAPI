namespace Infrastructure.Configurations.Mapper
{
    public interface IMapperAdapter
    {
        TTarget Map<TTarget>(object itemToMapFrom) where TTarget : class;

        TTarget Map<TSource, TTarget>(TSource itemToMapFrom) where TSource : class where TTarget : class;

        TTarget Map<TSource, TTarget>(TSource itemToMapFrom, TTarget itemToMapTo)
            where TSource : class where TTarget : class;

        IQueryable<TTarget> ProjectTo<TSource, TTarget>(IQueryable<TSource> source);

        TTarget MapWithMaxDepth<TTarget>(object itemToMapFrom, int maxDepth) where TTarget : class;

    }
}
