// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBigEvent_Template_RewardWndController : CommonRewardWindowStyleBaseController // TypeDefIndex: 14816
{

	// Fields
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xD8
	private uint m_TemplateUseType; // 0xE0
	private UINetworkTexture Background; // 0xE8
	private UINetworkTexture RepurchaseBtnTexture; // 0xF0
	private UINetworkTexture OKBtnTexture; // 0xF8
	private UILabel OKBtnLabel; // 0x100
	private UINetworkTexture CancelBtnTexture; // 0x108
	private UILabel CancelBtnLabel; // 0x110
	private UINetworkTexture OpenBtnTexture; // 0x118
	private UILabel OpenBtnLabel; // 0x120
	private UINetworkTexture FastEquipDisableTexture; // 0x128
	private UINetworkTexture FastEquipNormalTexture; // 0x130
	private UILabel FastEquipBtnLabel; // 0x138
	private UINetworkTexture ChooseBtnTexture; // 0x140
	private UILabel ChooseBtnLabel; // 0x148
	private UINetworkTexture ExchangeBtnTexture; // 0x150
	private UILabel ExchangeBtnLabel; // 0x158

	// Methods

	// RVA: 0x174E7A0 Offset: 0x174E7A0 VA: 0x174E7A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x174E844 Offset: 0x174E844 VA: 0x174E844 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x174F5F8 Offset: 0x174F5F8 VA: 0x174F5F8 Slot: 60
	protected override string GetGuideBtnSpriteName() { }

	// RVA: 0x174F65C Offset: 0x174F65C VA: 0x174F65C Slot: 61
	protected override string GetNormalBtnSpriteName() { }

	// RVA: 0x174F6C0 Offset: 0x174F6C0 VA: 0x174F6C0
	private Color GetGuideBtnLabelColor() { }

	// RVA: 0x174F724 Offset: 0x174F724 VA: 0x174F724
	private Color GetNormalBtnLabelColor() { }

	// RVA: 0x174F788 Offset: 0x174F788 VA: 0x174F788 Slot: 65
	public override Color GetFastEquipDisableColor() { }

	// RVA: 0x174F7EC Offset: 0x174F7EC VA: 0x174F7EC Slot: 64
	public override void AdjustBtnStyle(bool GuideOnLeft = false) { }

	// RVA: 0x174F09C Offset: 0x174F09C VA: 0x174F09C
	private void OnTemplateUIInit() { }

	// RVA: 0x174E934 Offset: 0x174E934 VA: 0x174E934
	private void HideOldBgAndCreateNewBg() { }

	// RVA: 0x174EBAC Offset: 0x174EBAC VA: 0x174EBAC
	private void FindLabel() { }

	// RVA: 0x174ED28 Offset: 0x174ED28 VA: 0x174ED28
	private void ReplayUIComponent() { }

	// RVA: 0x1750024 Offset: 0x1750024 VA: 0x1750024
	private UINetworkTexture CopyUISpriteToUINetworkTexture(GameObject go, int width = 0, int height = 0, int depth = 0) { }

	// RVA: 0x174FDC0 Offset: 0x174FDC0 VA: 0x174FDC0
	private UINetworkTexture CreateUINetworkTexture(string name, Transform parent, int width = 0, int height = 0, int depth = 0) { }

	// RVA: 0x1750224 Offset: 0x1750224 VA: 0x1750224
	public void .ctor() { }

	// RVA: 0x175022C Offset: 0x175022C VA: 0x175022C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1750234 Offset: 0x1750234 VA: 0x1750234
	public string <>iFixBaseProxy_GetGuideBtnSpriteName() { }

	// RVA: 0x175023C Offset: 0x175023C VA: 0x175023C
	public string <>iFixBaseProxy_GetNormalBtnSpriteName() { }

	// RVA: 0x1750244 Offset: 0x1750244 VA: 0x1750244
	public Color <>iFixBaseProxy_GetFastEquipDisableColor() { }

	// RVA: 0x175024C Offset: 0x175024C VA: 0x175024C
	public void <>iFixBaseProxy_AdjustBtnStyle(bool P0) { }
}
