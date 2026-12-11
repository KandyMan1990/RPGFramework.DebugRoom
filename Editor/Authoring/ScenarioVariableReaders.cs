using System.Collections.Generic;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;

namespace RPGFramework.DebugRoom.Authoring
{
    /// <summary>
    /// The scenarios setting a value of a variable, for the Variable Map's Delete to list: each of the map's own, by the
    /// variable's id, as a scenario keeps it. Here rather than under the room's define, as scenarios are authored
    /// whichever profile is active.
    /// </summary>
    internal sealed class ScenarioVariableReaders : IVariableReaders
    {
        private const string READER = "the scenario {0}";

        string[] IVariableReaders.ReadersOf(VariableMapAsset map, string variableName, uint variableId)
        {
            ScenarioLibrary library   = new ScenarioLibrary();
            ScenarioAsset[] scenarios = library.FindAll();
            List<string>    readers   = new List<string>();

            for (int i = 0; i < scenarios.Length; i++)
            {
                if (scenarios[i].VariableMap != map || !scenarios[i].Sets(variableId))
                {
                    continue;
                }

                string reader = string.Format(READER, scenarios[i].name);

                readers.Add(reader);
            }

            return readers.ToArray();
        }
    }
}
