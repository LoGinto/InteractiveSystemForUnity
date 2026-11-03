using System;
using UnityEngine;
using UnityEngine.Events;

namespace Conquerror.Interaction
{
    [Serializable]
    public class StringUnityEvent : UnityEvent<string>
    {
    }

    public class Pickup : Interactable
    {
        [SerializeField] string itemId = "item";
        [SerializeField] bool grantAsKey = true;
        [SerializeField] bool destroyOnPickup = true;

        public StringUnityEvent onPickedUp = new StringUnityEvent();

        public static event Action<string, Interactor> ItemPickedUp;

        public string ItemId => itemId;

        public Pickup()
        {
            prompt = "Pick up";
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            ItemPickedUp = null;
        }

        protected override void HandleInteract(Interactor interactor)
        {
            if (grantAsKey && interactor != null && interactor.Keys != null) interactor.Keys.Add(itemId);

            onPickedUp.Invoke(itemId);
            ItemPickedUp?.Invoke(itemId, interactor);

            if (destroyOnPickup) Destroy(gameObject);
            else gameObject.SetActive(false);
        }
    }
}
