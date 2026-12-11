using TMPro;
using Unity.Localization.Components;
using Unity.Scripting.LifecycleManagement;
using Unity.SmartStrings.PersistentVariables;
using UnityEngine;
using UnityEngine.UI;

public partial class PhotoshopInterface : MonoBehaviour
{
    [AutoStaticsCleanup] public static PhotoshopInterface instance;

    [SerializeField] private GameData data;

    [Space]
    [SerializeField] private Image realImage1;
    [SerializeField] private Image realImage2;

    [Space]
    public Slider sizeSlider;
    [SerializeField] private TextMeshProUGUI tmp_sliderSize;

    [Space]
    [SerializeField] private RectTransform toolsUpPopupRect;
    [SerializeField] private CanvasGroup toolsUpPopup;

    [Space]
    [SerializeField] private GameObject circleClose;

    [Space]
    [SerializeField] private LocalizeStringEvent fileTitleEvent;
    [SerializeField] private LocalizeStringEvent timerEvent;
    [SerializeField] private TextMeshProUGUI timer;
    [SerializeField] private Color timerGoodColor;
    [SerializeField] private Color timerMidColor;
    [SerializeField] private Color timerBadColor;

    private bool started = false;
    private float timeLeft;
    private bool timeLeft15 = false;
    private bool timeLeft5 = false;
    private int minutes;
    private int secs;
    private int prevSecs = -1;

    private const string _px = "{0} px";

    private IntVariable minutesVariable;
    private IntVariable secondsVariable;
    private StringVariable titleVariable;

    private void Awake()
    {
        instance = this;

        GameManager.OnPrepareLevel += Init;
        GameManager.OnWinLevel += CircleCloseOn;
        GameManager.OnCloseLevel += CircleCloseOff;

        CircleCloseOff();

        toolsUpPopup.gameObject.SetActive(false);
        toolsUpPopup.alpha = 0;

        IVariableGroup timerVariables = timerEvent.StringReference.LocalVariables;
        timerVariables.TryGetValue("minutes", out IVariable min);
        timerVariables.TryGetValue("seconds", out IVariable sec);

        minutesVariable = min as IntVariable;
        secondsVariable = sec as IntVariable;


        IVariableGroup titleVariables = fileTitleEvent.StringReference.LocalVariables;
        titleVariables.TryGetValue("fileTitle", out IVariable title);
        titleVariable = title as StringVariable;
    }

    private void OnDestroy()
    {
        GameManager.OnPrepareLevel -= Init;
        GameManager.OnWinLevel -= CircleCloseOn;
        GameManager.OnCloseLevel -= CircleCloseOff;
    }

    private void Update()
    {
        if (!GameManager.IsPlaying || !started || CharacterDialogue.instance.movementDisabled)
            return;

        if (timeLeft > 1)
        {
            timeLeft -= Time.deltaTime;
            FormatTime();

            if (timeLeft <= 16 && !timeLeft15)
            {
                timeLeft15 = true;
                GameManager.instance.TriggerBugAnimation();
                timer.color = timerMidColor;
            }
            else if (timeLeft <= 6 && !timeLeft5)
            {
                timeLeft5 = true;
                GameManager.instance.TriggerBugAnimation();
                timer.color = timerBadColor;
            }
        }
        else
        {
            GameManager.instance.LoseLevel();

            timerEvent.StringReference.TableEntryReference = "Programs_TimeLeft_Error";
        }
    }

    private void FormatTime()
    {
        minutes = Mathf.FloorToInt(timeLeft / 60f);
        secs = Mathf.FloorToInt(timeLeft % 60f);

        if (secs != prevSecs)
        {
            prevSecs = secs;

            minutesVariable.Value = minutes;
            secondsVariable.Value = secs;
            timerEvent.StringReference.RefreshString();
        }
        else
        {
            prevSecs = secs;
        }
    }

    public void Init(int level, bool __)
    {
        realImage1.sprite = data.levels[level].image;
        realImage2.sprite = data.levels[level].image;

        titleVariable.Value = data.levels[level].fileName;
        fileTitleEvent.StringReference.RefreshString();

        timeLeft = data.levels[level].timer;
        timerEvent.StringReference.TableEntryReference = "Programs_TimeLeft";
        timer.color = timerGoodColor;
        prevSecs = -1;

        started = true;
    }

    public void UpdateTextSize(float value)
    {
        tmp_sliderSize.SetText(_px, value);
        TilemapBrushes.UpdateBrushSize((int)value);
    }

    public void Open_ToolsUp_Popup()
    {
        toolsUpPopupRect.anchoredPosition = new(RaycastTransform.ScreenPosition.x, -54);

        for (int i = 0; i < toolsUpPopupRect.childCount; i++)
        {
            toolsUpPopupRect.GetChild(i).SetSiblingIndex(Random.Range(0, toolsUpPopupRect.childCount));
        }

        toolsUpPopup.alpha = 0;
        toolsUpPopup.gameObject.SetActive(true);
        LeanTween.alphaCanvas(toolsUpPopup, 1, 0.15f);
    }

    public void Close_ToolsUp_Popup()
    {
        LeanTween.alphaCanvas(toolsUpPopup, 0, 0.15f).setOnComplete(() =>
        {
            toolsUpPopup.gameObject.SetActive(false);
        });
    }

    public void SetCanDraw(bool on)
    {
        TilemapBrushes.CanDraw = on;
    }

    public void CircleCloseOn()
    {
        circleClose.SetActive(true);
    }

    public void CircleCloseOff()
    {
        started = false;

        circleClose.SetActive(false);
        timerEvent.StringReference.TableEntryReference = "Programs_TimeLeft_Zero";
    }
}