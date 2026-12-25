using System;

namespace TelemetryCore.Ecu
{
    /// <summary>
    /// Delegate = a type that describes the signature of a method. Any method with this
    /// signature can subscribe to EcuParameterService.ParametersChanged.
    /// </summary>
    public delegate void ParametersChangedEventHandler(object sender, ParametersChangedEventArgs e);

    public class ParametersChangedEventArgs : EventArgs
    {
        public ParametersChangedEventArgs(string message)
        {
            Message = message;
        }

        /// <summary>Short description of the change, for example "Added 'SW Version'".</summary>
        public string Message { get; }
    }
}
