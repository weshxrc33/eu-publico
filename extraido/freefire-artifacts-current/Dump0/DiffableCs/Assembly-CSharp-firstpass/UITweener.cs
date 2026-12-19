// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public abstract class UITweener : MonoBehaviour // TypeDefIndex: 41698
{

	// Fields
	public static UITweener current; // 0x0
	[HideInInspector]
	public UITweener.Method method; // 0x20
	[HideInInspector]
	public UITweener.Style style; // 0x24
	[HideInInspector]
	public AnimationCurve animationCurve; // 0x28
	[HideInInspector]
	public bool ignoreTimeScale; // 0x30
	[HideInInspector]
	public float delay; // 0x34
	[HideInInspector]
	public float duration; // 0x38
	[HideInInspector]
	public bool steeperCurves; // 0x3C
	[HideInInspector]
	public int tweenGroup; // 0x40
	[HideInInspector]
	public List<EventDelegate> onFinished; // 0x48
	[HideInInspector]
	public List<EventDelegate> onStartPlay; // 0x50
	[HideInInspector]
	public GameObject eventReceiver; // 0x58
	[HideInInspector]
	public string callWhenFinished; // 0x60
	private bool mStarted; // 0x68
	private float mStartTime; // 0x6C
	private float mDuration; // 0x70
	private float mAmountPerDelta; // 0x74
	private float mFactor; // 0x78
	private List<EventDelegate> mTemp; // 0x80

	// Properties
	public float amountPerDelta { get; }
	public float tweenFactor { get; set; }
	public Direction direction { get; }

	// Methods

	// RVA: 0x14EC12C Offset: 0x14EC12C VA: 0x14EC12C
	public float get_amountPerDelta() { }

	// RVA: 0x14EC17C Offset: 0x14EC17C VA: 0x14EC17C
	public float get_tweenFactor() { }

	// RVA: 0x14EC184 Offset: 0x14EC184 VA: 0x14EC184
	public void set_tweenFactor(float value) { }

	// RVA: 0x14EC1A4 Offset: 0x14EC1A4 VA: 0x14EC1A4
	public Direction get_direction() { }

	// RVA: 0x14EC218 Offset: 0x14EC218 VA: 0x14EC218
	private void Reset() { }

	// RVA: 0x14EC270 Offset: 0x14EC270 VA: 0x14EC270 Slot: 4
	protected virtual void Start() { }

	// RVA: 0x14EC494 Offset: 0x14EC494 VA: 0x14EC494
	private void OnEnable() { }

	// RVA: 0x14EC274 Offset: 0x14EC274 VA: 0x14EC274
	private void Update() { }

	// RVA: 0x14ECA50 Offset: 0x14ECA50 VA: 0x14ECA50
	public void SetOnStart(EventDelegate.Callback start) { }

	// RVA: 0x14ECAC0 Offset: 0x14ECAC0 VA: 0x14ECAC0
	public void SetOnFinished(EventDelegate.Callback del) { }

	// RVA: 0x14ECB30 Offset: 0x14ECB30 VA: 0x14ECB30
	public void SetOnFinished(EventDelegate del) { }

	// RVA: 0x14ECBA0 Offset: 0x14ECBA0 VA: 0x14ECBA0
	public void AddOnFinished(EventDelegate.Callback del) { }

	// RVA: 0x14ECC10 Offset: 0x14ECC10 VA: 0x14ECC10
	public void AddOnFinished(EventDelegate del) { }

	// RVA: 0x14ECC80 Offset: 0x14ECC80 VA: 0x14ECC80
	public void RemoveOnFinished(EventDelegate del) { }

	// RVA: 0x14ECD04 Offset: 0x14ECD04 VA: 0x14ECD04
	public void RemoveOnFinished() { }

	// RVA: 0x14ECDA0 Offset: 0x14ECDA0 VA: 0x14ECDA0
	private void OnDisable() { }

	// RVA: 0x14E4834 Offset: 0x14E4834 VA: 0x14E4834
	public void Sample(float factor, bool isFinished) { }

	// RVA: 0x14ECDA8 Offset: 0x14ECDA8 VA: 0x14ECDA8
	private float BounceLogic(float val) { }

	[Obsolete("Use PlayForward() instead")]
	// RVA: 0x14ECE84 Offset: 0x14ECE84 VA: 0x14ECE84
	public void Play() { }

	// RVA: 0x14ECF98 Offset: 0x14ECF98 VA: 0x14ECF98
	public void PlayForward() { }

	// RVA: 0x14ED01C Offset: 0x14ED01C VA: 0x14ED01C
	public void PlayReverse() { }

	// RVA: 0x14ED0A4 Offset: 0x14ED0A4 VA: 0x14ED0A4
	public void ResetDuraing() { }

	// RVA: 0x14ECF08 Offset: 0x14ECF08 VA: 0x14ECF08
	public void Play(bool forward) { }

	// RVA: 0x14E944C Offset: 0x14E944C VA: 0x14E944C
	public void ResetToBeginning() { }

	// RVA: 0x14ED0AC Offset: 0x14ED0AC VA: 0x14ED0AC
	public void ResetToForwardBeginning() { }

	// RVA: 0x14ED0C0 Offset: 0x14ED0C0 VA: 0x14ED0C0
	public void SetToEnd() { }

	// RVA: 0x14EC774 Offset: 0x14EC774 VA: 0x14EC774
	public void FireFinishEvents() { }

	// RVA: 0x14EC514 Offset: 0x14EC514 VA: 0x14EC514
	private void FireStartEvent() { }

	// RVA: 0x14ED0D8 Offset: 0x14ED0D8 VA: 0x14ED0D8
	public void Toggle() { }

	//  Slot: 5
	protected abstract void OnUpdate(float factor, bool isFinished);

	// RVA: -1 Offset: -1
	public static T Begin<T>(GameObject go, float duration) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E9488 Offset: 0x79E9488 VA: 0x79E9488
	|-UITweener.Begin<object>
	*/

	// RVA: 0x14ED1E0 Offset: 0x14ED1E0 VA: 0x14ED1E0 Slot: 6
	public virtual void SetStartToCurrentValue() { }

	// RVA: 0x14ED1E4 Offset: 0x14ED1E4 VA: 0x14ED1E4 Slot: 7
	public virtual void SetEndToCurrentValue() { }

	// RVA: 0x14E4BBC Offset: 0x14E4BBC VA: 0x14E4BBC
	protected void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Method // TypeDefIndex: 41696
{

	// Fields
	public int value__; // 0x0
	public const UITweener.Method Linear = 0;
	public const UITweener.Method EaseIn = 1;
	public const UITweener.Method EaseOut = 2;
	public const UITweener.Method EaseInOut = 3;
	public const UITweener.Method BounceIn = 4;
	public const UITweener.Method BounceOut = 5;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Style // TypeDefIndex: 41697
{

	// Fields
	public int value__; // 0x0
	public const UITweener.Style Once = 0;
	public const UITweener.Style Loop = 1;
	public const UITweener.Style PingPong = 2;
	public const UITweener.Style OnceEverytimeOnEnable = 3;
	public const UITweener.Style LoopResetOnEnable = 4;
	public const UITweener.Style OnceAlwaysEnable = 5;
	public const UITweener.Style PingPongResetOnEnable = 6;
}
