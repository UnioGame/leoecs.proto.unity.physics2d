<p align="center">
    <img src="./logo.png" alt="Proto">
</p>

# LeoECS Proto – Unity Physics2D events integration
Integration of Unity Physics2D events for LeoECS Proto.

> IMPORTANT! Requires C# 9 (or Unity >= 2021.2).

> IMPORTANT! Depends on: [Leopotam.EcsProto](https://gitverse.ru/leopotam/ecsproto), [Leopotam.EcsProto.QoL](https://gitverse.ru/leopotam/ecsproto-qol), [Leopotam.EcsProto.Unity](https://gitverse.ru/leopotam/ecsproto.unity).

> IMPORTANT! Use `DEBUG` builds for development and `RELEASE` builds for production: all internal checks/exceptions work only in `DEBUG` builds and are stripped in `RELEASE` builds to maximize performance.

> IMPORTANT! Tested on Unity 2021.3 (depends on it) and includes asmdef definitions so it compiles into separate assemblies and reduces main project recompile time.


# Social
Official blog: https://leopotam.ru


# Installation


## As a Unity package
Installable as a Unity package via a Git URL in the Package Manager or by editing `Packages/manifest.json` directly:
```
"ru.leopotam.ecsproto.unity.physics2d": "https://gitverse.ru/leopotam/ecsproto.unity.physics2d.git",
```


## As source code
You can clone the repository or download an archive from the releases page.


## Other sources
The official, working version is hosted at [https://gitverse.ru/leopotam/ecsproto.unity.physics2d](https://gitverse.ru/leopotam/ecsproto.unity.physics2d). All other sources (including *nuget*, *npm*, and other repositories) are unofficial clones or third‑party code with unknown content.


# Unity Physics2D module
The module consumes Unity physics events and registers them as components,
and consists of 2 parts: the aspect and the systems logic.


## Manual aspect wiring
To connect the physics2d integration aspect manually, add it to the main world aspect:
```c#
class Aspect1 : ProtoAspectInject {
    public readonly UnityPhysics2DAspect Physics2D;
    // Register other aspects here.
}
```


## Manual systems wiring
```c#
// Initialization of the environment.
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
using Leopotam.EcsProto.Unity.Physics2D;

IProtoSystems _systems;

void Start () {        
    _systems = new ProtoSystems (new ProtoWorld (new Aspect1 ()));
    _systems
    // Attach injection module.
        .AddModule (new AutoInjectModule ())
    // Attach Unity integration module.
        .AddModule (new UnityModule ())
        .Add (new TestSystem1 ())
    // Attach physics2d integration module.
        .AddModule (new UnityPhysics2DModule ())
        .Init ();
}
```

The physics2d module is added at the place where processed physics events will be cleaned up.
To separate the registration point and the cleanup point, you can use a named order point and pass it to the constructor:
```c#
// Initialization of the environment.
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
using Leopotam.EcsProto.Unity.Physics2D;

IProtoSystems _systems;

void Start () {        
    const int OrderPhysics2DClearPoint = 123;
    _systems = new ProtoSystems (new ProtoWorld (new Aspect1 ()));
    _systems
    // Attach injection module.
        .AddModule (new AutoInjectModule ())
    // Attach Unity integration module.
        .AddModule (new UnityModule ())
    // Attach physics2d integration module for the default world
    // with cleanup at the point with weight OrderPhysics2DClearPoint.
        .AddModule (new UnityPhysics2DModule (default, OrderPhysics2DClearPoint))
        .Add (new TestSystem1 ())
        .Init ();
}
```


## Automatic wiring of the whole module
```c#
// Initialization of the environment.
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
using Leopotam.EcsProto.Unity.Physics2D;

IProtoSystems _systems;

void Start () {
    const int OrderPhysics2DClearPoint = 123;
    ProtoModules modules = new ProtoModules (
        new AutoInjectModule (),
        new UnityModule (),
        new UnityPhysics2DModule (default, OrderPhysics2DClearPoint)
    );
    _systems = new ProtoSystems (new ProtoWorld (modules.BuildAspect ()));
    _systems
    // Attach composite module.
        .AddModule (modules.BuildModule ())
        .Add (new TestSystem1 ())
        .Init ();
}
```


# Events
All supported event types are described in the included physics2d aspect:
```c#
public sealed class UnityPhysics2DAspect : ProtoAspectInject {
    public readonly ProtoPool<UnityPhysics2DCollisionEnterEvent> CollisionEnterEvent;
    public readonly ProtoPool<UnityPhysics2DCollisionExitEvent> CollisionExitEvent;
    public readonly ProtoPool<UnityPhysics2DTriggerEnterEvent> TriggerEnterEvent;
    public readonly ProtoPool<UnityPhysics2DTriggerExitEvent> TriggerExitEvent;
}
```
You can build an iterator for handling reactions to events for any of them:
```c#
using Leopotam.EcsProto.Unity.Physics2D;

public class TestTriggerEnterEventSystem : IProtoRunSystem {
    [DI] UnityPhysics2DAspect _phys2DEvents;
    [DI] ProtoIt _triggerEnterIt = new (It.Inc<UnityPhysics2DTriggerEnterEvent> ());
    
    public void Run () {
        foreach (ProtoEntity entity in _triggerEnterIt) {
            ref UnityPhysics2DTriggerEnterEvent data = ref _phys2DEvents.TriggerEnterEvent.Get (entity);
            Debug.Log ("enter to trigger!", data.Sender);
        }
    }
}
```


# Actions
Actions (`xxxAction` classes) are `MonoBehaviour` components that listen to Unity physics events and generate the corresponding ECS events:
* UnityPhysics2DCollisionEnterAction
* UnityPhysics2DCollisionExitAction
* UnityPhysics2DTriggerEnterAction
* UnityPhysics2DTriggerExitAction


# License
The extension is released under the MIT-ZARYA license, [details here](./LICENSE.md).
