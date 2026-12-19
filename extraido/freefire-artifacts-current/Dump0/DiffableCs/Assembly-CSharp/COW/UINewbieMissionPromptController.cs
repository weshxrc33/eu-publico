// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewbieMissionPromptController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22808
{

	// Fields
	private const float UIFXDisplayDuration = 1;
	private UINewbieMissionPromptView m_View; // 0xB0
	private UIModelNewPlayerV3 m_ModelNewPlayerV3; // 0xB8
	private UIStandardItemMiniController m_GiftItemController; // 0xC0
	private uint m_UIFXHideDelayCall; // 0xC8
	private bool m_NeedPlayRefreshUIFX; // 0xCC

	// Methods

	// RVA: 0x3C6E81C Offset: 0x3C6E81C VA: 0x3C6E81C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C6E8D0 Offset: 0x3C6E8D0 VA: 0x3C6E8D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C6EAE0 Offset: 0x3C6EAE0 VA: 0x3C6EAE0
	public void SetViewData() { }

	// RVA: 0x3C6F13C Offset: 0x3C6F13C VA: 0x3C6F13C
	private void PlayRefreshUIFX() { }

	// RVA: 0x3C6F2A4 Offset: 0x3C6F2A4 VA: 0x3C6F2A4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C6F394 Offset: 0x3C6F394 VA: 0x3C6F394 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C6F420 Offset: 0x3C6F420 VA: 0x3C6F420 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C6F524 Offset: 0x3C6F524 VA: 0x3C6F524
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C6F5BC Offset: 0x3C6F5BC VA: 0x3C6F5BC
	private void <PlayRefreshUIFX>b__9_0() { }

	// RVA: 0x3C6F670 Offset: 0x3C6F670 VA: 0x3C6F670
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C6F678 Offset: 0x3C6F678 VA: 0x3C6F678
	public void <>iFixBaseProxy_OnUIDestory() { }
}
