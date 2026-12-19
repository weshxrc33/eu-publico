// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyDrawShopBtnController : UIBaseController // TypeDefIndex: 22538
{

	// Fields
	private UILobbyDrawShopBtnView m_View; // 0xB0
	private UICountDownController m_LobbyDrawShopCountDownCtrl; // 0xB8
	private List<UINetworkTexture> m_CDNIconList; // 0xC0
	private GameObject m_VFXInstance; // 0xC8
	private ResourceID m_VFXResId; // 0xD0
	private UIModelDrawShop m_ModelDrawShop; // 0xD8
	public uint LobbyDrawShopId; // 0xE0

	// Methods

	// RVA: 0x3B4F020 Offset: 0x3B4F020 VA: 0x3B4F020
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B4F0D4 Offset: 0x3B4F0D4 VA: 0x3B4F0D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B4F5F4 Offset: 0x3B4F5F4 VA: 0x3B4F5F4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B4F658 Offset: 0x3B4F658 VA: 0x3B4F658 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B4F6C4 Offset: 0x3B4F6C4 VA: 0x3B4F6C4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B4F894 Offset: 0x3B4F894 VA: 0x3B4F894
	public void SetCDNIcon() { }

	// RVA: 0x3B4FDB4 Offset: 0x3B4FDB4 VA: 0x3B4FDB4
	private List<string> GetLobbyEntranceCdnList(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x3B50200 Offset: 0x3B50200 VA: 0x3B50200
	private string GetLobbyEntranceAnimClipName(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x3B5033C Offset: 0x3B5033C VA: 0x3B5033C
	private string GetLobbyEntranceBubbleCdn(UIModelDrawShop.DrawShopContentDataBase contentData, out string language) { }

	// RVA: 0x3B50548 Offset: 0x3B50548 VA: 0x3B50548
	private string GetLobbyEntranceVfx(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x3B506D8 Offset: 0x3B506D8 VA: 0x3B506D8
	public void SetCDNBubble() { }

	// RVA: 0x3B50908 Offset: 0x3B50908 VA: 0x3B50908
	public void SetVFX() { }

	// RVA: 0x3B4F734 Offset: 0x3B4F734 VA: 0x3B4F734
	private void DestroyVFX() { }

	// RVA: 0x3B50BD8 Offset: 0x3B50BD8 VA: 0x3B50BD8
	public void SetViewData(uint lobbyDrawShopId) { }

	// RVA: 0x3B50C54 Offset: 0x3B50C54 VA: 0x3B50C54
	public void RefreshLobbyDrawShopEntrance() { }

	// RVA: 0x3B51004 Offset: 0x3B51004 VA: 0x3B51004
	public bool ShowLobbyDrawShopIntroIfNeed() { }

	// RVA: 0x3B51200 Offset: 0x3B51200 VA: 0x3B51200
	public void ResetTipsContainer(bool isShow) { }

	// RVA: 0x3B5127C Offset: 0x3B5127C VA: 0x3B5127C
	public void ResetLobbyDrawShopBubble() { }

	// RVA: 0x3B512E8 Offset: 0x3B512E8 VA: 0x3B512E8
	public bool IsLobbyDrawShopBubbleCanShow() { }

	// RVA: 0x3B51378 Offset: 0x3B51378 VA: 0x3B51378
	private void OnUILobbyDrawShopBtnClick() { }

	// RVA: 0x3B5175C Offset: 0x3B5175C VA: 0x3B5175C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B51838 Offset: 0x3B51838 VA: 0x3B51838
	private void <SetCDNIcon>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x3B51870 Offset: 0x3B51870 VA: 0x3B51870
	private void <SetCDNBubble>b__17_0() { }

	// RVA: 0x3B518D0 Offset: 0x3B518D0 VA: 0x3B518D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B518D8 Offset: 0x3B518D8 VA: 0x3B518D8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B518E0 Offset: 0x3B518E0 VA: 0x3B518E0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B518E8 Offset: 0x3B518E8 VA: 0x3B518E8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 22537
{

	// Fields
	public uint entranceType; // 0x10

	// Methods

	// RVA: 0x3B50FFC Offset: 0x3B50FFC VA: 0x3B50FFC
	public void .ctor() { }

	// RVA: 0x3B518F0 Offset: 0x3B518F0 VA: 0x3B518F0
	internal void <RefreshLobbyDrawShopEntrance>b__0() { }
}
