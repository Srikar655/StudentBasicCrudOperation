using System.Diagnostics;

namespace StudentProjectWithAngular
{
    /// <summary>
    /// A centralized static class for creating and managing ActivitySource instances.
    /// This follows the OpenTelemetry guidance for .NET.
    /// </summary>
    public static class Instrumentation
    {
        /// <summary>
        /// The name of the ActivitySource. This should be a unique name for your application or library.
        /// It's used to identify the source of the activities (traces).
        /// </summary>
        public const string ActivitySourceName = "StudentProjectWithAngular.Api";

        /// <summary>
        /// The static ActivitySource instance that will be used throughout the application
        /// to create new activities.
        /// </summary>
        public static readonly ActivitySource ActivitySource = new(ActivitySourceName, "1.0.0");
    }
}
