namespace LessonsSheet.Context.Interfaces
{
    /// <summary>
    /// Allows to get a context of database
    /// </summary>
    public interface IContextFactory
    {
        /// <summary>
        /// Returns database context
        /// </summary>
        IContext GetContext();
    }
}
