using Unity.Localization;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public partial class LocalizationChanger : MonoBehaviour
{
    [AutoStaticsCleanup] public static LocalizationChanger instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F2))
        {
            LocalizationSettings.SelectedLocale =
                LocalizationSettings.Instance.GetLocale(new LocaleIdentifier(
                    LocalizationSettings.SelectedLocale.Identifier.Code == "es" ? "en" : "es"));
        }
    }
}