using RPGFramework.Core;
using RPGFramework.DebugRoom.SharedTypes;
using RPGFramework.DI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.DebugRoom
{
    [RequireComponent(typeof(PanelRenderer))]
    internal sealed class DebugRoomModuleMonoBehaviour : MonoBehaviour, IModuleBindings
    {
        void IModuleBindings.Bind(IDIContainer sceneContainer)
        {
            sceneContainer.BindSingletonIfNotRegistered<IDebugRoomModule, DebugRoomModule>();
        }
    }
}
