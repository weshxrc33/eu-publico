// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/NGUI Progress Bar")]
public class UIProgressBar : UIWidgetContainer // TypeDefIndex: 41564
{

	// Fields
	public static UIProgressBar current; // 0x0
	public UIProgressBar.OnDragFinished onDragFinished; // 0x20
	public UIProgressBar.OnDragFinishedAfterOnChangeManually onDragFinishedAfterOnChangeManually; // 0x28
	public Transform thumb; // 0x30
	[SerializeField]
	[HideInInspector]
	protected UIWidget mBG; // 0x38
	[HideInInspector]
	[SerializeField]
	protected UIWidget mFG; // 0x40
	[SerializeField]
	[HideInInspector]
	protected float mValue; // 0x48
	[SerializeField]
	[HideInInspector]
	protected UIProgressBar.FillDirection mFill; // 0x4C
	protected bool mStarted; // 0x50
	protected Transform mTrans; // 0x58
	protected bool mIsDirty; // 0x60
	protected Camera mCam; // 0x68
	protected float mOffset; // 0x70
	public int numberOfSteps; // 0x74
	public List<EventDelegate> onChange; // 0x78
	public List<EventDelegate> onChangeManually; // 0x80

	// Properties
	public Transform cachedTransform { get; }
	public Camera cachedCamera { get; }
	public UIWidget foregroundWidget { get; set; }
	public UIWidget backgroundWidget { get; set; }
	public UIProgressBar.FillDirection fillDirection { get; set; }
	public float value { get; set; }
	public float alpha { get; set; }
	protected bool isHorizontal { get; }
	protected bool isInverted { get; }

	// Methods

	// RVA: 0x147CDEC Offset: 0x147CDEC VA: 0x147CDEC
	public Transform get_cachedTransform() { }

	// RVA: 0x147CEC0 Offset: 0x147CEC0 VA: 0x147CEC0
	public Camera get_cachedCamera() { }

	// RVA: 0x147CFDC Offset: 0x147CFDC VA: 0x147CFDC
	public UIWidget get_foregroundWidget() { }

	// RVA: 0x147CFE4 Offset: 0x147CFE4 VA: 0x147CFE4
	public void set_foregroundWidget(UIWidget value) { }

	// RVA: 0x147D0BC Offset: 0x147D0BC VA: 0x147D0BC
	public UIWidget get_backgroundWidget() { }

	// RVA: 0x147D0C4 Offset: 0x147D0C4 VA: 0x147D0C4
	public void set_backgroundWidget(UIWidget value) { }

	// RVA: 0x147D19C Offset: 0x147D19C VA: 0x147D19C
	public UIProgressBar.FillDirection get_fillDirection() { }

	// RVA: 0x147D1A4 Offset: 0x147D1A4 VA: 0x147D1A4
	public void set_fillDirection(UIProgressBar.FillDirection value) { }

	// RVA: 0x147D1F8 Offset: 0x147D1F8 VA: 0x147D1F8
	public float get_value() { }

	// RVA: 0x147D36C Offset: 0x147D36C VA: 0x147D36C
	public void set_value(float value) { }

	// RVA: 0x147D988 Offset: 0x147D988 VA: 0x147D988
	public float get_alpha() { }

	// RVA: 0x147DA98 Offset: 0x147DA98 VA: 0x147DA98
	public void set_alpha(float value) { }

	// RVA: 0x147E110 Offset: 0x147E110 VA: 0x147E110
	protected bool get_isHorizontal() { }

	// RVA: 0x147E120 Offset: 0x147E120 VA: 0x147E120
	protected bool get_isInverted() { }

	// RVA: 0x147D374 Offset: 0x147D374 VA: 0x147D374
	public void Set(float val, bool notify = true) { }

	// RVA: 0x147E134 Offset: 0x147E134 VA: 0x147E134
	public void Start() { }

	// RVA: 0x147E320 Offset: 0x147E320 VA: 0x147E320 Slot: 4
	protected virtual void Upgrade() { }

	// RVA: 0x147E324 Offset: 0x147E324 VA: 0x147E324 Slot: 5
	protected virtual void OnStart() { }

	// RVA: 0x147E328 Offset: 0x147E328 VA: 0x147E328
	protected void Update() { }

	// RVA: 0x147E36C Offset: 0x147E36C VA: 0x147E36C
	protected void OnValidate() { }

	// RVA: 0x147E4E4 Offset: 0x147E4E4 VA: 0x147E4E4
	protected float ScreenToValue(Vector2 screenPos) { }

	// RVA: 0x147E94C Offset: 0x147E94C VA: 0x147E94C Slot: 6
	protected virtual float LocalToValue(Vector2 localPos) { }

	// RVA: 0x147EB64 Offset: 0x147EB64 VA: 0x147EB64
	public void OnEnable() { }

	// RVA: 0x147EC14 Offset: 0x147EC14 VA: 0x147EC14 Slot: 7
	public virtual void ForceUpdate() { }

	// RVA: 0x147F904 Offset: 0x147F904 VA: 0x147F904
	protected void SetThumbPosition(Vector3 worldPos) { }

	// RVA: 0x147FC90 Offset: 0x147FC90 VA: 0x147FC90 Slot: 8
	public virtual void OnPan(Vector2 delta) { }

	// RVA: 0x147FD48 Offset: 0x147FD48 VA: 0x147FD48
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum FillDirection // TypeDefIndex: 41561
{

	// Fields
	public int value__; // 0x0
	public const UIProgressBar.FillDirection LeftToRight = 0;
	public const UIProgressBar.FillDirection RightToLeft = 1;
	public const UIProgressBar.FillDirection BottomToTop = 2;
	public const UIProgressBar.FillDirection TopToBottom = 3;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnDragFinished : MulticastDelegate // TypeDefIndex: 41562
{

	// Methods

	// RVA: 0x147FE58 Offset: 0x147FE58 VA: 0x147FE58
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x147FEF8 Offset: 0x147FEF8 VA: 0x147FEF8 Slot: 13
	public virtual void Invoke();

	// RVA: 0x147FF0C Offset: 0x147FF0C VA: 0x147FF0C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x147FF64 Offset: 0x147FF64 VA: 0x147FF64 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnDragFinishedAfterOnChangeManually : MulticastDelegate // TypeDefIndex: 41563
{

	// Methods

	// RVA: 0x147FFC8 Offset: 0x147FFC8 VA: 0x147FFC8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1480068 Offset: 0x1480068 VA: 0x1480068 Slot: 13
	public virtual void Invoke();

	// RVA: 0x148007C Offset: 0x148007C VA: 0x148007C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x14800D4 Offset: 0x14800D4 VA: 0x14800D4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
