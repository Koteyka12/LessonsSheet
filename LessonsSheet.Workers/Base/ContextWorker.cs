using LessonsSheet.Context.Interfaces;

namespace LessonsSheet.Workers.Base
{
    /// <summary> Тип "работников", взаимодействующих с базой данных summary>
    public abstract class ContextWorker
    {
        private readonly IContextFactory mContextFactory;

        /// <summary> Контекст базы данных </summary>
        protected IContext Context { get { return mContextFactory.GetContext(); } }

        public ContextWorker(IContextFactory contextFactory)
        {
            mContextFactory = contextFactory;
        }

        public void DetachAll()
            => Context.DetachAll();
    }
}
