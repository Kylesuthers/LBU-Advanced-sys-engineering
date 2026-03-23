using System;
using System.Diagnostics;
using System.Globalization;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Creates an array.
    /// Supported syntax:
    /// array name size
    /// array int name size
    /// array real name size
    /// </summary>
    public class MyArrayCommand : Command
    {
        private string name = string.Empty;
        private string sizeToken = string.Empty;
        private string typeToken = "int";

        /// <summary>
        /// Parses parameters for the array command.
        /// </summary>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            string text = (paramList ?? string.Empty).Trim();
            Debug.WriteLine($"[MyArrayCommand.Set] paramList='{paramList}', trimmed='{text}'");
            if (text.StartsWith("array ", StringComparison.OrdinalIgnoreCase))
                text = text[5..].TrimStart();

            var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new CommandException("Usage: array name size  OR  array int|real name size");

            int offset = 0;
            typeToken = "int";

            if (parts[0].Equals("int", StringComparison.OrdinalIgnoreCase) ||
                parts[0].Equals("real", StringComparison.OrdinalIgnoreCase))
            {
                typeToken = parts[0].ToLowerInvariant();
                offset = 1;
            }

            if (parts.Length - offset < 2)
                throw new CommandException("Usage: array name size  OR  array int|real name size");

            name = parts[offset];
            sizeToken = string.Join(" ", parts[(offset + 1)..]);

            Debug.WriteLine($"[MyArrayCommand.Set] typeToken='{typeToken}', name='{name}', sizeToken='{sizeToken}'");

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(sizeToken))
                throw new CommandException("Usage: array name size  OR  array int|real name size");
        }

        /// <summary>
        /// Executes the command and creates the array.
        /// </summary>
        public override void Execute()
        {
            double sizeValue;

            Debug.WriteLine($"[MyArrayCommand.Execute] name='{name}', typeToken='{typeToken}', sizeToken='{sizeToken}'");

            if (int.TryParse(sizeToken, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n))
            {
                sizeValue = n;
            }
            else
            {
                try
                {
                    sizeValue = MyExpressions.Evaluate(sizeToken, Program as MyStoredProgram);
                    Debug.WriteLine($"[MyArrayCommand.Execute] evaluated sizeValue={sizeValue}");
                }
                catch
                {
                    Debug.WriteLine($"[MyArrayCommand.Execute] failed to evaluate sizeToken='{sizeToken}'");
                    throw new CommandException($"Invalid array size expression: {sizeToken}");
                }
            }

            if (sizeValue % 1 != 0)
                throw new CommandException("Array size must be a whole number.");

            int size = (int)sizeValue;

            if (size < 1)
                throw new CommandException("Array size must be greater than zero.");

            try
            {
                var existing = ArrayStore.Instance.Get(name);

                if (existing.Length == size &&
                    existing.IsReal == typeToken.Equals("real", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                throw new CommandException($"Array '{name}' already exists.");
            }
            catch (KeyNotFoundException)
            {
                ArrayStore.Instance.Create(name, size, typeToken);
            }
        }

        /// <summary>
        /// Parameter checks are handled in Set().
        /// </summary>
        public override void CheckParameters(string[] parameter)
        {
        }
    }
}