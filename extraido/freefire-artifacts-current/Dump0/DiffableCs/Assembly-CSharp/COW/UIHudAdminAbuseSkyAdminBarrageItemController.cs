// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseSkyAdminBarrageItemController : UIBaseController // TypeDefIndex: 15825
{

	// Fields
	private const int ItemDepth = 50;
	private const string ColonText = ":";
	private const float StickerGap = 5;
	private const float StickerHeight = 34;
	private UIAdminAbuseSkyAdminBarrageItemView m_View; // 0xB0
	private UITable m_NameTable; // 0xB8
	private VFXCreateHelper m_CountVFX; // 0xC0
	private ParticleSystem[] m_CountParticles; // 0xC8
	private bool m_IsLaunched; // 0xD0
	private bool m_CountVFXPending; // 0xD1
	private int m_Count; // 0xD4
	private bool m_ReserveCount; // 0xD8
	private float m_CountWidth; // 0xDC
	private float m_BackgroundRightRelative; // 0xE0
	private int m_BackgroundRightAbsolute; // 0xE4
	private ulong m_CurrentMessageID; // 0xE8
	private bool m_ShowingSticker; // 0xF0
	private bool m_StickerLayoutDirty; // 0xF1
	private uint m_StickerBindingVersion; // 0xF4
	private AdminAbuseIconLoader.AsyncSpriteBinding m_StickerBinding; // 0xF8
	[CompilerGenerated]
	private bool <IsContentReady>k__BackingField; // 0x100
	[CompilerGenerated]
	private bool <HasContentFailed>k__BackingField; // 0x101
	private float m_LocalMinX; // 0x104
	private float m_LocalMaxX; // 0x108

	// Properties
	public bool IsContentReady { get; set; }
	public bool HasContentFailed { get; set; }
	public bool IsReady { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1AFA56C Offset: 0x1AFA56C VA: 0x1AFA56C
	public bool get_IsContentReady() { }

	[CompilerGenerated]
	// RVA: 0x1AFA574 Offset: 0x1AFA574 VA: 0x1AFA574
	private void set_IsContentReady(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1AFA57C Offset: 0x1AFA57C VA: 0x1AFA57C
	public bool get_HasContentFailed() { }

	[CompilerGenerated]
	// RVA: 0x1AFA584 Offset: 0x1AFA584 VA: 0x1AFA584
	private void set_HasContentFailed(bool value) { }

	// RVA: 0x1AFA3E8 Offset: 0x1AFA3E8 VA: 0x1AFA3E8
	public bool get_IsReady() { }

	// RVA: 0x1AFA58C Offset: 0x1AFA58C VA: 0x1AFA58C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AFA638 Offset: 0x1AFA638 VA: 0x1AFA638 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AF95F8 Offset: 0x1AF95F8 VA: 0x1AF95F8
	public void SetVisible(bool visible) { }

	// RVA: 0x1AF82A4 Offset: 0x1AF82A4 VA: 0x1AF82A4
	public void SetCount(int count) { }

	// RVA: 0x1AF9BA8 Offset: 0x1AF9BA8 VA: 0x1AF9BA8
	public void OnLaunched() { }

	// RVA: 0x1AFB48C Offset: 0x1AFB48C VA: 0x1AFB48C
	private void RequestCountVFX() { }

	// RVA: 0x1AFB058 Offset: 0x1AFB058 VA: 0x1AFB058
	private void OnCountVFXCreated(VFXCreateHelper helper) { }

	// RVA: 0x1AFB714 Offset: 0x1AFB714 VA: 0x1AFB714
	private void TryPlayCountVFX() { }

	// RVA: 0x1AFB5E0 Offset: 0x1AFB5E0 VA: 0x1AFB5E0
	private void StopCountParticles() { }

	// RVA: 0x1AFB224 Offset: 0x1AFB224 VA: 0x1AFB224
	private void ResetCountVFX() { }

	// RVA: 0x1AFB8D4 Offset: 0x1AFB8D4 VA: 0x1AFB8D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1AF8CDC Offset: 0x1AF8CDC VA: 0x1AF8CDC
	public void ResolveLocalXRange(out float minX, out float maxX) { }

	// RVA: 0x1AF9684 Offset: 0x1AF9684 VA: 0x1AF9684
	public void SetMessage(ONOCBPMHABM record) { }

	// RVA: 0x1AFB334 Offset: 0x1AFB334 VA: 0x1AFB334
	private void ClearStickerBinding() { }

	// RVA: 0x1AFBA68 Offset: 0x1AFBA68 VA: 0x1AFBA68
	private static string ResolveSenderName(ONOCBPMHABM record) { }

	// RVA: 0x1AFBFE8 Offset: 0x1AFBFE8 VA: 0x1AFBFE8
	private void ApplyStickerScale() { }

	// RVA: 0x1AFC084 Offset: 0x1AFC084 VA: 0x1AFC084
	private void OnStickerLoaded(ulong messageId) { }

	// RVA: 0x1AF84A4 Offset: 0x1AF84A4 VA: 0x1AF84A4
	public void RefreshStickerLayoutIfNeeded() { }

	// RVA: 0x1AFBBB0 Offset: 0x1AFBBB0 VA: 0x1AFBBB0
	private void LayoutRow() { }

	// RVA: 0x1AFC11C Offset: 0x1AFC11C VA: 0x1AFC11C
	private void CacheLocalXRange() { }

	// RVA: 0x1AFC220 Offset: 0x1AFC220 VA: 0x1AFC220
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1AFC2B8 Offset: 0x1AFC2B8 VA: 0x1AFC2B8
	private bool <OnUIInit>b__33_0() { }

	// RVA: 0x1AFC39C Offset: 0x1AFC39C VA: 0x1AFC39C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AFC3A4 Offset: 0x1AFC3A4 VA: 0x1AFC3A4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 15824
{

	// Fields
	public UIHudAdminAbuseSkyAdminBarrageItemController <>4__this; // 0x10
	public uint version; // 0x18
	public ulong messageId; // 0x20

	// Methods

	// RVA: 0x1AFC3AC Offset: 0x1AFC3AC VA: 0x1AFC3AC
	public void .ctor() { }

	// RVA: 0x1AFC3B4 Offset: 0x1AFC3B4 VA: 0x1AFC3B4
	internal bool <SetMessage>b__0() { }

	// RVA: 0x1AFC49C Offset: 0x1AFC49C VA: 0x1AFC49C
	internal void <SetMessage>b__1(bool success) { }
}
