// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/Tooltip")]
public class UITooltip : MonoBehaviour // TypeDefIndex: 41820
{

	// Fields
	protected static UITooltip mInstance; // 0x0
	public Camera uiCamera; // 0x20
	public UILabel text; // 0x28
	public GameObject tooltipRoot; // 0x30
	public UISprite background; // 0x38
	public float appearSpeed; // 0x40
	public bool scalingTransitions; // 0x44
	protected GameObject mTooltip; // 0x48
	protected Transform mTrans; // 0x50
	protected float mTarget; // 0x58
	protected float mCurrent; // 0x5C
	protected Vector3 mPos; // 0x60
	protected Vector3 mSize; // 0x6C
	protected UIWidget[] mWidgets; // 0x78

	// Properties
	public static bool isVisible { get; }

	// Methods

	// RVA: 0x13FE8B4 Offset: 0x13FE8B4 VA: 0x13FE8B4
	public static bool get_isVisible() { }

	// RVA: 0x13FE9A0 Offset: 0x13FE9A0 VA: 0x13FE9A0
	private void Awake() { }

	// RVA: 0x13FE9FC Offset: 0x13FE9FC VA: 0x13FE9FC
	private void OnDestroy() { }

	// RVA: 0x13FEA4C Offset: 0x13FEA4C VA: 0x13FEA4C Slot: 4
	protected virtual void Start() { }

	// RVA: 0x13FEBC0 Offset: 0x13FEBC0 VA: 0x13FEBC0 Slot: 5
	protected virtual void Update() { }

	// RVA: 0x13FEEC0 Offset: 0x13FEEC0 VA: 0x13FEEC0 Slot: 6
	protected virtual void SetAlpha(float val) { }

	// RVA: 0x13FEF50 Offset: 0x13FEF50 VA: 0x13FEF50 Slot: 7
	protected virtual void SetText(string tooltipText) { }

	[Obsolete("Use UITooltip.Show instead")]
	// RVA: 0x13FF7B0 Offset: 0x13FF7B0 VA: 0x13FF7B0
	public static void ShowText(string text) { }

	// RVA: 0x13FF8A8 Offset: 0x13FF8A8 VA: 0x13FF8A8
	public static void Show(string text) { }

	// RVA: 0x13FF9A0 Offset: 0x13FF9A0 VA: 0x13FF9A0
	public static void Hide() { }

	// RVA: 0x13FFA9C Offset: 0x13FFA9C VA: 0x13FFA9C
	public void .ctor() { }
}
