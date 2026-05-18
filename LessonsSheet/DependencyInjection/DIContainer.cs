using Unity;

namespace LessonsSheet.DependencyInjection
{
    /// <summary>
    /// Manage current DI Container
    /// </summary>
    public class DIContainer
    {
        private DIContainer() { }

        private static UnityContainer container;

        /// <summary>
        /// Returns an instance of container
        /// </summary>
        public static UnityContainer Container
        {
            get
            {
                return container ??= new UnityContainer(); // if container != null, than return him; else return "container = new UnityContainer()"
            }
        }

        public static T Resolve<T>()
        {
            return Container.Resolve<T>();
        }
    }
}
