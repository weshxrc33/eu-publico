// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/Root")]
[ExecuteInEditMode]
public class UIRoot : MonoBehaviour // TypeDefIndex: 41807
{

	// Fields
	public static List<UIRoot> list; // 0x0
	private float m_aspect; // 0x20
	public UIRoot.Scaling scalingStyle; // 0x24
	public readonly int manualWidth; // 0x28
	public readonly int manualHeight; // 0x2C
	public int minimumHeight; // 0x30
	public int maximumHeight; // 0x34
	public bool fitWidth; // 0x38
	public bool fitHeight; // 0x39
	public bool adjustByDPI; // 0x3A
	public bool shrinkPortraitUI; // 0x3B
	private int mActiveHeight; // 0x3C
	private int mActiveWidth; // 0x40
	private int mSizeFrame; // 0x44
	private int mEnableFrame; // 0x48
	private Transform mTrans; // 0x50
	public static Action<UIRoot> OnAwake; // 0x8

	// Properties
	public UIRoot.Constraint constraint { get; }
	public UIRoot.Scaling activeScaling { get; }
	public int activeHeight { get; }
	public int activeWidth { get; }
	public float pixelSizeAdjustment { get; }

	// Methods

	// RVA: 0x13F1CF4 Offset: 0x13F1CF4 VA: 0x13F1CF4
	public UIRoot.Constraint get_constraint() { }

	// RVA: 0x13F1DC4 Offset: 0x13F1DC4 VA: 0x13F1DC4
	public UIRoot.Scaling get_activeScaling() { }

	// RVA: 0x13F1DD4 Offset: 0x13F1DD4 VA: 0x13F1DD4
	public int get_activeHeight() { }

	// RVA: 0x13F2328 Offset: 0x13F2328 VA: 0x13F2328
	public int get_activeWidth() { }

	// RVA: 0x13F1E84 Offset: 0x13F1E84 VA: 0x13F1E84
	private int calcActiveHeight() { }

	// RVA: 0x13F2454 Offset: 0x13F2454 VA: 0x13F2454
	public void ResetActiveWidthAndHeight() { }

	// RVA: 0x13F2468 Offset: 0x13F2468 VA: 0x13F2468
	public float get_pixelSizeAdjustment() { }

	// RVA: 0x13F26F0 Offset: 0x13F26F0 VA: 0x13F26F0
	public static float GetPixelSizeAdjustment(GameObject go) { }

	// RVA: 0x13F25EC Offset: 0x13F25EC VA: 0x13F25EC
	public float GetPixelSizeAdjustment(int height) { }

	// RVA: 0x13F27DC Offset: 0x13F27DC VA: 0x13F27DC Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x13F28B0 Offset: 0x13F28B0 VA: 0x13F28B0 Slot: 5
	protected virtual void OnEnable() { }

	// RVA: 0x13F29D8 Offset: 0x13F29D8 VA: 0x13F29D8 Slot: 6
	protected virtual void OnDisable() { }

	// RVA: 0x13F2A7C Offset: 0x13F2A7C VA: 0x13F2A7C Slot: 7
	protected virtual void Start() { }

	// RVA: 0x13F2E08 Offset: 0x13F2E08 VA: 0x13F2E08
	private void Update() { }

	// RVA: 0x13F2C24 Offset: 0x13F2C24 VA: 0x13F2C24
	public void UpdateScale(bool updateAnchors = true) { }

	// RVA: 0x13F2E10 Offset: 0x13F2E10 VA: 0x13F2E10
	public static void Broadcast(string funcName) { }

	// RVA: 0x13F2F84 Offset: 0x13F2F84 VA: 0x13F2F84
	public static void Broadcast(string funcName, object param) { }

	// RVA: 0x13F3140 Offset: 0x13F3140 VA: 0x13F3140
	public void .ctor() { }

	// RVA: 0x13F316C Offset: 0x13F316C VA: 0x13F316C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Scaling // TypeDefIndex: 41805
{

	// Fields
	public int value__; // 0x0
	public const UIRoot.Scaling Flexible = 0;
	public const UIRoot.Scaling Constrained = 1;
	public const UIRoot.Scaling ConstrainedOnMobiles = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Constraint // TypeDefIndex: 41806
{

	// Fields
	public int value__; // 0x0
	public const UIRoot.Constraint Fit = 0;
	public const UIRoot.Constraint Fill = 1;
	public const UIRoot.Constraint FitWidth = 2;
	public const UIRoot.Constraint FitHeight = 3;
}
