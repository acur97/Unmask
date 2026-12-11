using Cysharp.Threading.Tasks;
using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class GameManager : MonoBehaviour
{
    [AutoStaticsCleanup] public static bool readyIntro = false;
    [AutoStaticsCleanup] public static GameManager instance;

    [AutoStaticsCleanup] public static Action<int, bool> OnPrepareLevel;
    [AutoStaticsCleanup] public static int CurrentLevel;
    [AutoStaticsCleanup] public static bool IsPlaying;
    [AutoStaticsCleanup] public static Action OnWinLevel;
    [AutoStaticsCleanup] public static Action OnLoseLevel;
    [AutoStaticsCleanup] public static Action OnCloseLevel;

    [SerializeField] private GameData data;
    [SerializeField] private Graphic blackFade;

    [Space]
    [SerializeField] private Animator tabletAnim;

    [Space]
    [SerializeField] private IconLevel iconPrefab;
    private IconLevel[] icons;
    [SerializeField] private Transform iconParent;
    private int childIcon;

    private int clearedLevelIndex = -1;
    private bool avalible = false;

    private void Awake()
    {
        instance = this;

        QualitySettings.maxQueuedFrames = 1;

        if (readyIntro)
        {
            readyIntro = false;

            blackFade.color = Color.black;
            blackFade.CrossFadeAlpha(0, 1, false);
        }
        else
        {
            blackFade.CrossFadeAlpha(0, 0, false);
        }

        SetIcons().Forget();
    }

    private async UniTaskVoid SetIcons()
    {
        clearedLevelIndex = PlayerPrefs.GetInt(Hash._LevelIndex, 0);

        icons = await Extensions.AsyncInstantiate(iconPrefab, data.levels.Length, iconParent);

        for (int i = 0; i < icons.Length; i++)
        {
            if (i <= clearedLevelIndex)
            {
                icons[i].Set(i, true, data.levels[i].fileName);
            }
            else
            {
                icons[i].Set(i, false, data.levels[i].fileName);
            }
        }
    }

    private async UniTaskVoid Start()
    {
        if (clearedLevelIndex == 0)
        {
            await UniTask.WaitForSeconds(2);
            CharacterDialogue.instance.Conversation_Tutorial();
        }
    }

    public void ResetScene()
    {
        Cursor.visible = true;
        SceneManager.LoadScene(1);
    }

    public void WinLevel()
    {
        PlayerPrefs.SetInt(Hash._LevelIndex, CurrentLevel + 1);
        clearedLevelIndex = PlayerPrefs.GetInt(Hash._LevelIndex, 0);

        IsPlaying = false;
        OnWinLevel?.Invoke();

        childIcon = CurrentLevel + 1;
        if (childIcon < icons.Length)
        {
            icons[childIcon].ClearIcon();
        }

        if (CurrentLevel == 0)
        {
            CharacterDialogue.instance.Conversation_EndTutorial();
        }
        else if (CurrentLevel == data.levels.Length - 1)
        {
            CharacterDialogue.instance.Conversation_EndGame();
        }
    }

    public void LoseLevel()
    {
        IsPlaying = false;

        OnLoseLevel?.Invoke();

        tabletAnim.SetTrigger(Hash._Close);
    }

    public void CloseLevel()
    {
        IsPlaying = false;

        OnCloseLevel?.Invoke();
    }

    public void StartLevel(int level)
    {
        CurrentLevel = level;

        avalible = icons[CurrentLevel].isAvalible && CurrentLevel < clearedLevelIndex;
        OnPrepareLevel?.Invoke(CurrentLevel, avalible);

        if (avalible)
        {
            CharacterDialogue.instance.Conversation_OpenClearedLevel();
        }
        else if (CurrentLevel != 0)
        {
            CharacterDialogue.instance.Conversation_OpenCorruptedLevel();
        }

        IsPlaying = true;
    }

    public void TriggerBugAnimation()
    {
        tabletAnim.SetTrigger(Hash._Bug);
    }
}