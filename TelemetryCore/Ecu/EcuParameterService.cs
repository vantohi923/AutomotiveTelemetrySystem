using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TelemetryCore.Ecu
{
    /// <summary>
    /// All the operations the user can do with the parameters.
    /// The UI talks only to this class; nothing is stored without being validated here.
    /// </summary>
    public class EcuParameterService
    {
        private const long MaxFileSizeBytes = 1024 * 1024;

        private readonly IParameterRepository _repository;
        private readonly ParameterValidator _validator;

        public EcuParameterService(IParameterRepository repository, ParameterValidator validator)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        /// <summary>Raised after every successful change, so the UI knows when to refresh.</summary>
        public event ParametersChangedEventHandler ParametersChanged;

        public List<EcuParameter> GetAll()
        {
            return _repository.GetAll();
        }

        public OperationResult Add(EcuParameter parameter)
        {
            List<string> errors = _validator.Validate(parameter, _repository.GetAll());
            if (errors.Count > 0) return new OperationResult(errors);

            _repository.Add(parameter);
            OnParametersChanged($"Added '{parameter.Name}'.");
            return OperationResult.Ok();
        }

        /// <param name="currentName">The name before editing (the user may change the name too).</param>
        /// <param name="updated">The parameter with the new data.</param>
        public OperationResult Update(string currentName, EcuParameter updated)
        {
            EcuParameter current = _repository.Find(currentName);
            if (current == null) return OperationResult.Fail($"Parameter '{currentName}' does not exist.");

            // Compare by name, not by reference: a database repository returns new objects
            // at every read, so "p != current" would keep the parameter and it would conflict with itself.
            IEnumerable<EcuParameter> others = _repository.GetAll()
                .Where(p => !string.Equals(p.Name, current.Name, StringComparison.OrdinalIgnoreCase));
            List<string> errors = _validator.Validate(updated, others);
            if (errors.Count > 0) return new OperationResult(errors);

            Replace(current, updated);
            OnParametersChanged($"Updated '{updated.Name}'.");
            return OperationResult.Ok();
        }

        public OperationResult Delete(string name)
        {
            if (!_repository.Remove(name)) return OperationResult.Fail($"Parameter '{name}' does not exist.");

            OnParametersChanged($"Deleted '{name}'.");
            return OperationResult.Ok();
        }

        /// <summary>Reads the file and handles the errors that come from the disk.</summary>
        public OperationResult ImportValuesFromFile(string path)
        {
            string text;
            try
            {
                if (new FileInfo(path).Length > MaxFileSizeBytes)
                {
                    return OperationResult.Fail("The file is bigger than 1 MB. Is it the right file?");
                }

                text = File.ReadAllText(path);
            }
            catch (IOException ex) // File not found, file locked by another program...
            {
                return OperationResult.Fail($"The file could not be read: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                return OperationResult.Fail($"No permission to read the file: {ex.Message}");
            }

            return ImportValues(text);
        }

        /// <summary>
        /// Updates the values of existing parameters. All or nothing: if one entry is wrong,
        /// nothing is changed, so the ECU data never ends up half old and half new.
        /// </summary>
        public OperationResult ImportValues(string text)
        {
            List<string> errors;
            List<ParameterFileEntry> entries = ParameterFileParser.Parse(text, out errors);
            var updatedParameters = new List<EcuParameter>();

            foreach (ParameterFileEntry entry in entries)
            {
                EcuParameter current = _repository.Find(entry.Name);
                if (current == null)
                {
                    errors.Add($"Line {entry.LineNumber}: unknown parameter '{entry.Name}'.");
                    continue;
                }

                // Name, address and length stay the same, so only the value must be checked.
                EcuParameter updated = EcuParameterFactory.Create(
                    current.Type, current.Name, current.StartAddress, current.Length, entry.Value);

                errors.AddRange(updated.GetValueErrors()
                    .Select(error => $"Line {entry.LineNumber}: {current.Name}: {error}"));
                updatedParameters.Add(updated);
            }

            if (errors.Count > 0) return new OperationResult(errors);

            foreach (EcuParameter updated in updatedParameters)
            {
                Replace(_repository.Find(updated.Name), updated);
            }

            OnParametersChanged($"Imported {updatedParameters.Count} value(s) from file.");
            return OperationResult.Ok();
        }

        private void Replace(EcuParameter current, EcuParameter updated)
        {
            _repository.Remove(current.Name);
            _repository.Add(updated);
        }

        private void OnParametersChanged(string message)
        {
            // "?." because the event is null when nobody has subscribed.
            ParametersChanged?.Invoke(this, new ParametersChangedEventArgs(message));
        }
    }
}
