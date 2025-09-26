<p align="center">
    <img src="./logo.png" alt="Proto">
</p>

# LeoECS Proto - интеграция событий Unity Physics2D
Интеграция событий Unity Physics2D для LeoECS Proto.

> **ВАЖНО!** Требует C#9 (или Unity >=2021.2).

> **ВАЖНО!** Зависит от: [Leopotam.EcsProto](https://gitverse.ru/leopotam/ecsproto), [Leopotam.EcsProto.QoL](https://gitverse.ru/leopotam/ecsproto-qol), [Leopotam.EcsProto.Unity](https://gitverse.ru/leopotam/ecsproto.unity).

> **ВАЖНО!** Не забывайте использовать `DEBUG`-версии билдов для разработки и `RELEASE`-версии билдов для релизов: все внутренние проверки/исключения будут работать только в `DEBUG`-версиях и удалены для увеличения производительности в `RELEASE`-версиях.

> **ВАЖНО!** Проверено на Unity 2021.3 (зависит от нее) и содержит asmdef-описания для компиляции в виде отдельных сборок и уменьшения времени рекомпиляции основного проекта.


# Социальные ресурсы
Официальный блог: https://leopotam.ru


# Установка


## В виде unity модуля
Поддерживается установка в виде unity-модуля через git-ссылку в PackageManager или прямое редактирование `Packages/manifest.json`:
```
"ru.leopotam.ecsproto.unity.physics2d": "https://gitverse.ru/leopotam/ecsproto.unity.physics2d.git",
```


## В виде исходников
Код так же может быть склонирован или получен в виде архива со страницы релизов.


## Прочие источники
Официальная работоспособная версия размещена по адресу [https://gitverse.ru/leopotam/ecsproto.unity.physics2d](https://gitverse.ru/leopotam/ecsproto.unity.physics2d), все остальные версии (включая *nuget*, *npm* и прочие репозитории) являются неофициальными клонами или сторонним кодом с неизвестным содержимым.


# UnityPhysics2D модуль
Модуль выполняет очистку полученных событий с unity-физики и их регистрацию в качестве компонентов,
состоит из 2 частей - аспекта и логики.


## Подключение аспекта в ручном режиме
Для подключения аспекта physics2d интеграции в ручном режиме достаточно добавить его в главный аспект мира:
```c#
class Aspect1 : ProtoAspectInject {
    public readonly UnityPhysics2DAspect Physics2D;
    // Регистрация прочих аспектов.
}
```


## Подключение логики в ручном режиме
```c#
// Инициализация окружения.
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
using Leopotam.EcsProto.Unity.Physics2D;

IProtoSystems _systems;

void Start () {        
    _systems = new ProtoSystems (new ProtoWorld (new Aspect1 ()));
    _systems
        // Подключение модуля инъекции.
        .AddModule (new AutoInjectModule ())
        // Подключение модуля интеграции unity.
        .AddModule (new UnityModule ())
        .Add (new TestSystem1 ())
        // Подключение модуля интеграции physics2d.
        .AddModule (new UnityPhysics2DModule ())
        .Init ();
}
```

Модуль physics2d подключается в том месте, в котором будет производиться очистка отработавших событий физики.
Для того, чтобы разделить место регистрации и место удаления событий, можно воспользоваться
именованной точкой и указать ее в конструкторе:
```c#
// Инициализация окружения.
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
using Leopotam.EcsProto.Unity.Physics2D;

IProtoSystems _systems;

void Start () {        
    const int OrderPhysics2DClearPoint = 123;
    _systems = new ProtoSystems (new ProtoWorld (new Aspect1 ()));
    _systems
        // Подключение модуля инъекции.
        .AddModule (new AutoInjectModule ())
        // Подключение модуля интеграции unity.
        .AddModule (new UnityModule ())
        // Подключение модуля интеграции physics2d для мира по умолчанию
        // с очисткой в точке с весом OrderPhysics2DClearPoint.
        .AddModule (new UnityPhysics2DModule (default, OrderPhysics2DClearPoint))
        .Add (new TestSystem1 ())
        .Init ();
}
```


## Подключение модуля целиком в автоматическом режиме
```c#
// Инициализация окружения.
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
        // Подключение композитного модуля.
        .AddModule (modules.BuildModule ())
        .Add (new TestSystem1 ())
        .Init ();
}
```


# События
Все поддерживаемые типы событий описаны в подключаемом physics2d-аспекте:
```c#
public sealed class UnityPhysics2DAspect : ProtoAspectInject {
    public readonly ProtoPool<UnityPhysics2DCollisionEnterEvent> CollisionEnterEvent;
    public readonly ProtoPool<UnityPhysics2DCollisionExitEvent> CollisionExitEvent;
    public readonly ProtoPool<UnityPhysics2DTriggerEnterEvent> TriggerEnterEvent;
    public readonly ProtoPool<UnityPhysics2DTriggerExitEvent> TriggerExitEvent;
}
```
По любому из них можно собрать итератор для обработки реакции на действия пользователя:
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


# Действия
Действия (классы `xxxAction`) - это `MonoBehaviour`-компоненты, которые слушают события unity-физики и генерируют соответствующие ECS-события:
* UnityPhysics2DCollisionEnterAction
* UnityPhysics2DCollisionExitAction
* UnityPhysics2DTriggerEnterAction
* UnityPhysics2DTriggerExitAction


# Лицензия
Расширение выпускается под лицензией MIT-ZARYA, [подробности тут](./LICENSE.md).
