// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCPhotoCutWindowController : UIPopupWindowController // TypeDefIndex: 18920
{

	// Fields
	private UIUGCPhotoCutWindowView m_View; // 0xF0
	private UIRoot m_Root; // 0xF8
	private float m_TweenTime; // 0x100
	private bool m_IsPressed; // 0x104
	private bool m_IsRotate; // 0x105
	private bool m_IsApproaching; // 0x106
	private AnimationCurve m_ApproachCurse; // 0x108
	private AnimationCurve m_RotateCurse; // 0x110
	private Vector3 m_OriginPos; // 0x118
	private Vector3 m_DestPos; // 0x124
	private Vector3 m_OriginScale; // 0x130
	private Vector3 m_DestScale; // 0x13C
	private UIUGCPhotoCutWindowController.Orientation m_OriginOrientation; // 0x148
	private UIUGCPhotoCutWindowController.Orientation m_DestOrientation; // 0x14C
	private SceneEditSlotInfo m_SlotInfo; // 0x150
	private Texture2D m_OwnedSourceTexture; // 0x158
	private BNOIPMIBMLF mEditGame; // 0x160
	public Action Callback; // 0x168
	private static Dictionary<int, Quaternion> m_Orientation2Rotation; // 0x0
	private int m_CoverHeight; // 0x170
	private int m_CoverWidth; // 0x174

	// Methods

	// RVA: 0x2952574 Offset: 0x2952574 VA: 0x2952574
	private void Update() { }

	// RVA: 0x2952B0C Offset: 0x2952B0C VA: 0x2952B0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2952BB8 Offset: 0x2952BB8 VA: 0x2952BB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29533A4 Offset: 0x29533A4 VA: 0x29533A4
	public void SetImage(string path) { }

	// RVA: 0x2953684 Offset: 0x2953684 VA: 0x2953684
	private void ReleaseOwnedSourceTexture() { }

	// RVA: 0x2953BF4 Offset: 0x2953BF4 VA: 0x2953BF4
	public void SetSlotInfo(SceneEditSlotInfo info) { }

	// RVA: 0x2953C64 Offset: 0x2953C64 VA: 0x2953C64
	private void OnBgPress(GameObject go, bool state) { }

	// RVA: 0x2953D68 Offset: 0x2953D68 VA: 0x2953D68
	private void OnBgGesture(List<LeanFinger> fingers) { }

	// RVA: 0x2953F78 Offset: 0x2953F78 VA: 0x2953F78
	private void OnBgDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x2953868 Offset: 0x2953868 VA: 0x2953868
	private void CheckApproach() { }

	// RVA: 0x2952644 Offset: 0x2952644 VA: 0x2952644
	private void AutoApproach(float time) { }

	// RVA: 0x2954150 Offset: 0x2954150 VA: 0x2954150
	private void DoRotate() { }

	// RVA: 0x2954224 Offset: 0x2954224 VA: 0x2954224
	private void BtnOnClose() { }

	// RVA: 0x2954288 Offset: 0x2954288 VA: 0x2954288
	private void BtnOnSaveAsCover() { }

	// RVA: 0x295463C Offset: 0x295463C VA: 0x295463C
	private Rect GetCoverPreviewScreenRect() { }

	// RVA: 0x2952864 Offset: 0x2952864 VA: 0x2952864
	private void AutoRoatate(float time) { }

	// RVA: 0x2953EF8 Offset: 0x2953EF8 VA: 0x2953EF8
	public bool CanInteractive() { }

	// RVA: 0x29549A4 Offset: 0x29549A4 VA: 0x29549A4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2954CB8 Offset: 0x2954CB8 VA: 0x2954CB8
	public void .ctor() { }

	// RVA: 0x2954DA4 Offset: 0x2954DA4 VA: 0x2954DA4
	private static void .cctor() { }

	// RVA: 0x2954EFC Offset: 0x2954EFC VA: 0x2954EFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2954F04 Offset: 0x2954F04 VA: 0x2954F04
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum Orientation // TypeDefIndex: 18918
{

	// Fields
	public int value__; // 0x0
	public const UIUGCPhotoCutWindowController.Orientation UP = 0;
	public const UIUGCPhotoCutWindowController.Orientation RIGHT = 1;
	public const UIUGCPhotoCutWindowController.Orientation DOWN = 2;
	public const UIUGCPhotoCutWindowController.Orientation LEFT = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 18919
{

	// Fields
	public RenderTexture renderTexture; // 0x10
	public Rect coverScreenRect; // 0x18
	public int captureWidth; // 0x28
	public int captureHeight; // 0x2C
	public UIUGCPhotoCutWindowController <>4__this; // 0x30

	// Methods

	// RVA: 0x2954634 Offset: 0x2954634 VA: 0x2954634
	public void .ctor() { }

	// RVA: 0x2954F0C Offset: 0x2954F0C VA: 0x2954F0C
	internal void <BtnOnSaveAsCover>b__0() { }
}
