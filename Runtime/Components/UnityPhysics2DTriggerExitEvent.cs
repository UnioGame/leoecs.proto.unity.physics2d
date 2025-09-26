// ----------------------------------------------------------------------------
// Лицензия MIT-ZARYA
// (c) 2025 Leopotam <leopotam@yandex.ru>
// ----------------------------------------------------------------------------

using UnityEngine;

namespace Leopotam.EcsProto.Unity.Physics2D {
    public struct UnityPhysics2DTriggerExitEvent {
        public string SenderName;
        public GameObject Sender;
        public Collider2D Collider;
    }
}
