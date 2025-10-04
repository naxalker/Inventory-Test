using UnityEngine;
using Zenject;

public class InventoryInstaller : MonoInstaller
{
    [SerializeField] private int _initialCapacity = 20;

    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<Inventory>().AsSingle().WithArguments(_initialCapacity).NonLazy();

        SignalBusInstaller.Install(Container);
        Container.DeclareSignal<SlotClickedSignal>();
        Container.DeclareSignal<SlotEnteredSignal>();
        Container.DeclareSignal<SlotExitedSignal>();
        Container.DeclareSignal<SlotBeginDragSignal>();
        Container.DeclareSignal<SlotEndDragSignal>();
        Container.DeclareSignal<SlotDragSignal>();
        Container.DeclareSignal<SlotDropSignal>();
    }
}