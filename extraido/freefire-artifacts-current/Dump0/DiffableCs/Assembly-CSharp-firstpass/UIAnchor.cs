// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Anchor")]
public class UIAnchor : MonoBehaviour // TypeDefIndex: 41734
{

	// Fields
	public Camera uiCamera; // 0x20
	public GameObject container; // 0x28
	public UIAnchor.Side side; // 0x30
	public bool runOnlyOnce; // 0x34
	public bool doNotRound2Int; // 0x35
	public Vector2 relativeOffset; // 0x38
	public Vector2 pixelOffset; // 0x40
	public bool cameraSizeFitNotch; // 0x48
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; // 0x50
	private Transform mTrans; // 0x58
	private Animation mAnim; // 0x60
	private Rect mRect; // 0x68
	private UIRoot mRoot; // 0x78
	private bool mStarted; // 0x80

	// Methods

	// RVA: 0x14FEBF4 Offset: 0x14FEBF4 VA: 0x14FEBF4
	private void OnEnable() { }

	// RVA: 0x14FEC74 Offset: 0x14FEC74 VA: 0x14FEC74
	private void OnDestroy() { }

	// RVA: 0x14FEE30 Offset: 0x14FEE30 VA: 0x14FEE30
	public void ScreenSizeChanged() { }

	// RVA: 0x14FFD20 Offset: 0x14FFD20 VA: 0x14FFD20
	public void Start() { }

	// RVA: 0x14FEE50 Offset: 0x14FEE50 VA: 0x14FEE50
	private void Update() { }

	// RVA: 0x1500100 Offset: 0x1500100 VA: 0x1500100
	public void DoUpdate(bool checkStarted = false) { }

	// RVA: 0x1500140 Offset: 0x1500140 VA: 0x1500140
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Side // TypeDefIndex: 41733
{

	// Fields
	public int value__; // 0x0
	public const UIAnchor.Side BottomLeft = 0;
	public const UIAnchor.Side Left = 1;
	public const UIAnchor.Side TopLeft = 2;
	public const UIAnchor.Side Top = 3;
	public const UIAnchor.Side TopRight = 4;
	public const UIAnchor.Side Right = 5;
	public const UIAnchor.Side BottomRight = 6;
	public const UIAnchor.Side Bottom = 7;
	public const UIAnchor.Side Center = 8;
}
