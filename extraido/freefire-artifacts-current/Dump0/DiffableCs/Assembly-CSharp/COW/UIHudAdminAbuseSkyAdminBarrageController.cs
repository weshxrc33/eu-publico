// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseSkyAdminBarrageController : UIBaseController // TypeDefIndex: 15823
{

	// Fields
	private readonly UIHudAdminAbuseSkyAdminBarrageController.HudBarrageConfig m_Config; // 0xB0
	private readonly List<UIHudAdminAbuseSkyAdminBarrageController.ActiveBarrage> m_Active; // 0xB8
	private readonly Stack<UIHudAdminAbuseSkyAdminBarrageItemController> m_FreeItems; // 0xC0
	private UIModelAdminAbuse m_Model; // 0xC8
	private UIAdminAbuseSkyAdminBarrageRootView m_View; // 0xD0
	private Transform m_UiRootTransform; // 0xD8
	private UIRoot m_UiRoot; // 0xE0
	private int m_TotalItemCount; // 0xE8
	private UIBaseScene.AsyncUICreationRequest m_ItemCreation; // 0xF0
	private bool m_ItemCreateFailed; // 0xF8
	private ulong m_FailedCreationMessageID; // 0x100
	private float m_LastItemUse; // 0x108
	private const float PrepareTimeoutSeconds = 5;
	private const float TotalPrepareTimeoutSeconds = 15;
	private float m_ActualPrepareStartedAt; // 0x10C
	private ulong m_PreparingMessageID; // 0x110
	private float m_PrepareStartedAt; // 0x118
	private UIHudAdminAbuseSkyAdminBarrageItemController m_PendingItem; // 0x120
	private ulong m_PendingMessageID; // 0x128

	// Methods

	// RVA: 0x1AF738C Offset: 0x1AF738C VA: 0x1AF738C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AF7438 Offset: 0x1AF7438 VA: 0x1AF7438 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AF777C Offset: 0x1AF777C VA: 0x1AF777C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AF78F8 Offset: 0x1AF78F8 VA: 0x1AF78F8
	private void Update() { }

	// RVA: 0x1AF7AC8 Offset: 0x1AF7AC8 VA: 0x1AF7AC8
	private void TickActive(float now) { }

	// RVA: 0x1AF7D84 Offset: 0x1AF7D84 VA: 0x1AF7D84
	private void TryStartNext(float now) { }

	// RVA: 0x1AF8624 Offset: 0x1AF8624 VA: 0x1AF8624
	private void DiscardPreparingRecord(ONOCBPMHABM expected) { }

	// RVA: 0x1AF8A2C Offset: 0x1AF8A2C VA: 0x1AF8A2C
	private bool PreparePending(ONOCBPMHABM record, Vector2 halfScreen) { }

	// RVA: 0x1AF8ED0 Offset: 0x1AF8ED0 VA: 0x1AF8ED0
	private void Launch(int lane, float now, Vector2 halfScreen, float minX, float maxX, UIModelAdminAbuse.HudBarrageGroup group) { }

	// RVA: 0x1AF8E10 Offset: 0x1AF8E10 VA: 0x1AF8E10
	private int FindFreeLane(float halfWidth, float candidateSpeed) { }

	// RVA: 0x1AF9C2C Offset: 0x1AF9C2C VA: 0x1AF9C2C
	private bool IsLaneFree(int lane, float halfWidth, float candidateSpeed) { }

	// RVA: 0x1AF8D5C Offset: 0x1AF8D5C VA: 0x1AF8D5C
	private float ResolveSpeed(float halfWidth, float minX, float maxX) { }

	// RVA: 0x1AF87A8 Offset: 0x1AF87A8 VA: 0x1AF87A8
	private Vector2 ResolveHalfScreen() { }

	// RVA: 0x1AF7628 Offset: 0x1AF7628 VA: 0x1AF7628
	private void CacheUIRoot() { }

	// RVA: 0x1AF9554 Offset: 0x1AF9554 VA: 0x1AF9554
	private float ResolveLaneY(Vector2 halfScreen, int lane) { }

	// RVA: 0x1AF91F4 Offset: 0x1AF91F4 VA: 0x1AF91F4
	private UIHudAdminAbuseSkyAdminBarrageItemController AcquireItem() { }

	// RVA: 0x1AF818C Offset: 0x1AF818C VA: 0x1AF818C
	private void ReleaseItem(UIHudAdminAbuseSkyAdminBarrageItemController item) { }

	// RVA: 0x1AF8540 Offset: 0x1AF8540 VA: 0x1AF8540
	private void ReleasePending() { }

	// RVA: 0x1AF9EA8 Offset: 0x1AF9EA8 VA: 0x1AF9EA8
	public void .ctor() { }

	// RVA: 0x1AFA114 Offset: 0x1AFA114 VA: 0x1AFA114
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AFA11C Offset: 0x1AFA11C VA: 0x1AFA11C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class HudBarrageConfig // TypeDefIndex: 15820
{

	// Fields
	public float Duration; // 0x10
	public int MaxLaneCount; // 0x14
	public float LaneHeightStep; // 0x18
	public float TopMargin; // 0x1C
	public float RowHalfHeight; // 0x20
	public float LaneSafetyMargin; // 0x24
	public int MaxItemCount; // 0x28

	// Methods

	// RVA: 0x1AFA074 Offset: 0x1AFA074 VA: 0x1AFA074
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ActiveBarrage // TypeDefIndex: 15821
{

	// Fields
	public UIHudAdminAbuseSkyAdminBarrageItemController Item; // 0x10
	public Transform ItemTransform; // 0x18
	public UIModelAdminAbuse.HudBarrageGroup Group; // 0x20
	public int Lane; // 0x28
	public float StartTime; // 0x2C
	public float FromX; // 0x30
	public float ToX; // 0x34
	public float FixedY; // 0x38

	// Methods

	// RVA: 0x1AF9BA0 Offset: 0x1AF9BA0 VA: 0x1AF9BA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 15822
{

	// Fields
	public UIHudAdminAbuseSkyAdminBarrageController <>4__this; // 0x10
	public ulong creatingMessageID; // 0x18

	// Methods

	// RVA: 0x1AF9EA0 Offset: 0x1AF9EA0 VA: 0x1AF9EA0
	public void .ctor() { }

	// RVA: 0x1AFA124 Offset: 0x1AFA124 VA: 0x1AFA124
	internal bool <AcquireItem>b__0() { }

	// RVA: 0x1AFA190 Offset: 0x1AFA190 VA: 0x1AFA190
	internal void <AcquireItem>b__1(UIBaseController controller) { }
}
