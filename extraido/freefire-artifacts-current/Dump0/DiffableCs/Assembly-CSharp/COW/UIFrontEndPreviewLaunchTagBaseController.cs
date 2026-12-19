// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewLaunchTagBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewLaunchTagBaseView>, IUIModelDataChangeObserver // TypeDefIndex: 24258
{

	// Fields
	private UIModelInventory m_ModelInventory; // 0xD8
	private UILaunchTagFrameController m_LaunchTag; // 0xE0
	private uint m_ItemID; // 0xE8
	private uint m_TagID; // 0xEC
	private bool m_IsCommonLaunchTag; // 0xF0
	private bool m_DisplayServerProgress; // 0xF1
	private bool m_CheckTimeIfOwnThisTag; // 0xF2

	// Methods

	// RVA: 0x432B360 Offset: 0x432B360 VA: 0x432B360 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x432B450 Offset: 0x432B450 VA: 0x432B450
	private void InitTagCtrl() { }

	// RVA: 0x432B6BC Offset: 0x432B6BC VA: 0x432B6BC
	public bool ShowLaunchTag(uint itemID, uint tagID, bool displayServerProgress, bool checkTimeIfOwnThisTag) { }

	// RVA: 0x432B758 Offset: 0x432B758 VA: 0x432B758
	private bool _ShowLaunchTag() { }

	// RVA: 0x432BA74 Offset: 0x432BA74 VA: 0x432BA74
	private void OnObtainLaunchTag() { }

	// RVA: 0x432BAD4 Offset: 0x432BAD4 VA: 0x432BAD4 Slot: 62
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x432BBE8 Offset: 0x432BBE8 VA: 0x432BBE8 Slot: 63
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x432BC74 Offset: 0x432BC74 VA: 0x432BC74
	protected void .ctor() { }

	// RVA: 0x432BCD4 Offset: 0x432BCD4 VA: 0x432BCD4
	public void <>iFixBaseProxy_OnUIInit() { }
}
