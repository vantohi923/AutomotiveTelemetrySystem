using System.Collections.Generic;

namespace TelemetryCore.Ecu
{
    /// <summary>
    /// Result of an add/edit/delete/import. Invalid user input is a normal situation,
    /// so it is reported as a list of messages and not as an exception.
    /// </summary>
    public class OperationResult
    {
        public OperationResult(List<string> errors)
        {
            Errors = errors;
        }

        public IReadOnlyList<string> Errors { get; }

        public bool Success
        {
            get { return Errors.Count == 0; }
        }

        public static OperationResult Ok()
        {
            return new OperationResult(new List<string>());
        }

        public static OperationResult Fail(string error)
        {
            return new OperationResult(new List<string> { error });
        }
    }
}
