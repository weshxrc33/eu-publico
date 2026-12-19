// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISeasonReplayDestinyWeaponItemController : UIBaseController // TypeDefIndex: 23414
{

	// Fields
	private float ModelPosX; // 0xAC
	private float ModelPosY; // 0xB0
	private Camera m_Camera; // 0xB8
	private UIWidget m_PreviewBorder; // 0xC0
	private GameObject m_EvtListener; // 0xC8
	private UIModelCollection m_ModelCollection; // 0xD0
	private UIModelInventory m_ModelInventory; // 0xD8
	private Coroutine m_RotateWeaponCoroutine; // 0xE0
	private GameObject m_PreviewWeaponObj; // 0xE8
	private EDestinyWeaponType m_PreviewType; // 0xF0
	private uint m_PreviewWeaponId; // 0xF4
	private float m_ScaleCoefficient; // 0xF8
	private const float RotateRate = 0.5;

	// Methods

	// RVA: 0x3F6E2A4 Offset: 0x3F6E2A4 VA: 0x3F6E2A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F6E350 Offset: 0x3F6E350 VA: 0x3F6E350 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F6E44C Offset: 0x3F6E44C VA: 0x3F6E44C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F6E848 Offset: 0x3F6E848 VA: 0x3F6E848
	public void SetPreviewCamear(Camera cam) { }

	// RVA: 0x3F6E934 Offset: 0x3F6E934 VA: 0x3F6E934
	public void SetPreviewBorder(UIWidget previewBorder) { }

	// RVA: 0x3F6EE40 Offset: 0x3F6EE40 VA: 0x3F6EE40
	public void SetEventListener(GameObject evtListener) { }

	[IDTag(0)]
	// RVA: 0x3F6EEA4 Offset: 0x3F6EEA4 VA: 0x3F6EEA4
	public void ShowPreview(uint weaponId, EDestinyWeaponType type, float scaleTimes = 1) { }

	[IDTag(1)]
	// RVA: 0x3F6F858 Offset: 0x3F6F858 VA: 0x3F6F858
	public void ShowPreview() { }

	// RVA: 0x3F6E740 Offset: 0x3F6E740 VA: 0x3F6E740
	public void ClosePreview() { }

	// RVA: 0x3F6F8D8 Offset: 0x3F6F8D8 VA: 0x3F6F8D8
	private void OnDragStart(GameObject gameObject) { }

	// RVA: 0x3F6F944 Offset: 0x3F6F944 VA: 0x3F6F944
	private void OnDraging(GameObject go, Vector2 delta) { }

	// RVA: 0x3F6FAE0 Offset: 0x3F6FAE0 VA: 0x3F6FAE0
	private void OnDragEnd(GameObject gameObject) { }

	[IteratorStateMachine]
	// RVA: 0x3F6FB80 Offset: 0x3F6FB80 VA: 0x3F6FB80
	private IEnumerator ResetWeapon() { }

	// RVA: 0x3F6EF40 Offset: 0x3F6EF40 VA: 0x3F6EF40
	private void Refresh3dWeapon(uint weaponId) { }

	// RVA: 0x3F6FC34 Offset: 0x3F6FC34 VA: 0x3F6FC34
	private void ReadConfig(ref GameObject go) { }

	// RVA: 0x3F6EA30 Offset: 0x3F6EA30 VA: 0x3F6EA30
	private void CalculateModelPos(UIWidget previewBorder) { }

	// RVA: 0x3F6FF60 Offset: 0x3F6FF60 VA: 0x3F6FF60
	private void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, bool calculateYPos = false, float scaley = 0.5, float offsetX = 0) { }

	// RVA: 0x3F706B8 Offset: 0x3F706B8 VA: 0x3F706B8
	private void AutoShift3DPreview(ref GameObject go, float scalex, float scaley, bool useY, float offsetX = 0) { }

	// RVA: 0x3F700F0 Offset: 0x3F700F0 VA: 0x3F700F0
	private void AutoGen3DPreviewCollider(GameObject go) { }

	// RVA: 0x3F70DE8 Offset: 0x3F70DE8 VA: 0x3F70DE8
	private bool CheckInvaildCollider(Renderer render) { }

	// RVA: 0x3F70FDC Offset: 0x3F70FDC VA: 0x3F70FDC
	public void .ctor() { }

	// RVA: 0x3F71064 Offset: 0x3F71064 VA: 0x3F71064
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F7106C Offset: 0x3F7106C VA: 0x3F7106C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetWeapon>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23413
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplayDestinyWeaponItemController <>4__this; // 0x20
	private Quaternion <lerproate>5__2; // 0x28
	private float <time>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F71074 Offset: 0x3F71074 VA: 0x3F71074
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F710A0 Offset: 0x3F710A0 VA: 0x3F710A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F710A4 Offset: 0x3F710A4 VA: 0x3F710A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F71314 Offset: 0x3F71314 VA: 0x3F71314 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F7131C Offset: 0x3F7131C VA: 0x3F7131C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F7135C Offset: 0x3F7135C VA: 0x3F7135C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
