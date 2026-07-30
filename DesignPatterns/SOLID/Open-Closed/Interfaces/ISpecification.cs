namespace DesignPatterns.SOLID.Open_Closed.Interfaces
{
    public interface ISpecification<T>
    {
        bool isSatisfied(T t);
    }

}
