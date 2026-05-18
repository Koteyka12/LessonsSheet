using LessonsSheet.Context.Interfaces;
using LessonsSheet.Workers.Base;
using LessonsSheet.Workers.Interfaces;

namespace LessonsSheet.Workers
{
    /// <inheritdoc cref="IDataEditorWorker"/>
    public class DataEditorWorker : ContextWorker, IDataEditorWorker
    {
        public DataEditorWorker(IContextFactory contextFactory)
            : base(contextFactory)
        { }

        public void SaveEditorContextes()
            => Context.SaveChanges();

        public bool DirtyCheck()
        {
            return Context.HasChanges();
        }
    }
}
