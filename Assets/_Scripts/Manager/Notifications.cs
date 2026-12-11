using Cysharp.Threading.Tasks;
using Unity.Localization;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public partial class Notifications : MonoBehaviour
{
    [AutoStaticsCleanup] public static Notifications instance;

    [SerializeField] private NotificationPopup prefab;
    [SerializeField] private Transform parent;

    [Space]
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clip;

    private void Awake()
    {
        instance = this;
    }

    public async UniTaskVoid ShowPopup(LocalizedString message)
    {
        (await Extensions.AsyncInstantiate(prefab, parent)).Init(message.GetLocalizedString());
        source.PlayOneShot(clip);
    }
}