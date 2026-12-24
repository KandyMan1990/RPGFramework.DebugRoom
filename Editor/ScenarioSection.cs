using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.DebugRoom.Editor
{
    /// <summary>The debug room's scenarios, each picked from the project's, as its tab is there only under the room's define.</summary>
    internal sealed class ScenarioSection : IGameDataSection
    {
        private const string TITLE = "Scenario";

        string IGameDataSection.Tab => GameDataTabs.DEBUG_ROOM;

        int IGameDataSection.Order => GameDataTabs.DEBUG_ROOM_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();
            IScenarioLibrary              scenarios  = new ScenarioLibrary();

            return inspectors.Create(scenarios.AssetType, TITLE);
        }
    }
}
