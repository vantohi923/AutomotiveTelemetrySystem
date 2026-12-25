using System;
using System.Collections.Generic;
using System.Linq;

namespace TelemetryCore.Ecu
{
    /// <summary>
    /// Keeps the parameters in a Dictionary with the name as key:
    /// fast search by name (needed for the file import) and no duplicate names.
    /// </summary>
    public class InMemoryParameterRepository : IParameterRepository
    {
        private readonly Dictionary<string, EcuParameter> _parameters =
            new Dictionary<string, EcuParameter>(StringComparer.OrdinalIgnoreCase);

        public List<EcuParameter> GetAll()
        {
            return _parameters.Values.OrderBy(p => p.StartAddress).ToList();
        }

        public EcuParameter Find(string name)
        {
            EcuParameter parameter;
            return _parameters.TryGetValue(name, out parameter) ? parameter : null;
        }

        public void Add(EcuParameter parameter)
        {
            _parameters.Add(parameter.Name, parameter);
        }

        public bool Remove(string name)
        {
            return _parameters.Remove(name);
        }
    }
}
