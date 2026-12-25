using System.Collections.Generic;

namespace TelemetryCore.Ecu
{
    /// <summary>
    /// Where the parameters are stored. The service depends on this interface, so the
    /// in-memory storage can be replaced with a database without changing the business logic.
    /// </summary>
    public interface IParameterRepository
    {
        /// <summary>All parameters, ordered by start address.</summary>
        List<EcuParameter> GetAll();

        /// <summary>Returns null when the parameter does not exist.</summary>
        EcuParameter Find(string name);

        void Add(EcuParameter parameter);

        bool Remove(string name);
    }
}
