// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Stretch")]
public class UIStretch : MonoBehaviour // TypeDefIndex: 41813
{

	// Fields
	public Camera uiCamera; // 0x20
	public GameObject container; // 0x28
	public UIStretch.Style style; // 0x30
	public bool runOnlyOnce; // 0x34
	public Vector2 relativeSize; // 0x38
	public Vector2 initialSize; // 0x40
	public Vector2 borderPadding; // 0x48
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; // 0x50
	private Transform mTrans; // 0x58
	private UIWidget mWidget; // 0x60
	private UISprite mSprite; // 0x68
	private UIPanel mPanel; // 0x70
	private UIRoot mRoot; // 0x78
	private Animation mAnim; // 0x80
	private Rect mRect; // 0x88
	private bool mStarted; // 0x98

	// Methods

	// RVA: 0x13F9330 Offset: 0x13F9330 VA: 0x13F9330
	private void Awake() { }

	// RVA: 0x13F9630 Offset: 0x13F9630 VA: 0x13F9630
	private void OnDestroy() { }

	// RVA: 0x13F97EC Offset: 0x13F97EC VA: 0x13F97EC
	public void ScreenSizeChanged() { }

	// RVA: 0x13FA5D4 Offset: 0x13FA5D4 VA: 0x13FA5D4
	private void Start() { }

	// RVA: 0x13F980C Offset: 0x13F980C VA: 0x13F980C
	private void Update() { }

	// RVA: 0x13FA7FC Offset: 0x13FA7FC VA: 0x13FA7FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Style // TypeDefIndex: 41812
{

	// Fields
	public int value__; // 0x0
	public const UIStretch.Style None = 0;
	public const UIStretch.Style Horizontal = 1;
	public const UIStretch.Style Vertical = 2;
	public const UIStretch.Style Both = 3;
	public const UIStretch.Style BasedOnHeight = 4;
	public const UIStretch.Style FillKeepingRatio = 5;
	public const UIStretch.Style FitInternalKeepingRatio = 6;
}
