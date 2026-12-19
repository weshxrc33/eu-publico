// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2MysteryMallBtnController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17540
{

	// Fields
	private const float CDNIconCarouselInterval = 5;
	private UILobbyNewMysteryMallBtnView m_View; // 0xB0
	private UICountDownController m_MysteryMallCountCtrl; // 0xB8
	private UIModelMysteryShop m_ModelMysteryShop; // 0xC0
	private GameObject m_NormalVFXOBJ; // 0xC8
	private ResourceID m_NormalVFXResId; // 0xD0
	private GameObject m_ChangeVFXOBJ; // 0xD8
	private ResourceID m_ChangeVFXResId; // 0xE0
	private uint m_DelayCallId; // 0xE4
	private readonly List<string> m_CDNIconUrlList; // 0xE8
	private uint m_CDNIconCarouselDelayCallId; // 0xF0
	private uint m_CDNIconLoadRequestVersion; // 0xF4
	private int m_CDNIconIndex; // 0xF8
	private bool m_HasCDNIconDisplayed; // 0xFC
	private uint m_DelayCallShowCountDownId; // 0x100
	private bool m_IsInTeam; // 0x104

	// Methods

	// RVA: 0x2300680 Offset: 0x2300680 VA: 0x2300680
	public static ResourceID GetResourceID() { }

	// RVA: 0x230072C Offset: 0x230072C VA: 0x230072C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2300CD8 Offset: 0x2300CD8 VA: 0x2300CD8
	private void RequestGetMysteryMallInfo() { }

	// RVA: 0x2300AC4 Offset: 0x2300AC4 VA: 0x2300AC4
	private void SetCDNIcon() { }

	// RVA: 0x2300E00 Offset: 0x2300E00 VA: 0x2300E00
	private void AddCDNIconUrl(MysteryShopBgSubType subType) { }

	// RVA: 0x23010D8 Offset: 0x23010D8 VA: 0x23010D8
	private void LoadCDNIcon(int index) { }

	// RVA: 0x23012F8 Offset: 0x23012F8 VA: 0x23012F8
	private void PreloadNextCDNIcon() { }

	// RVA: 0x230144C Offset: 0x230144C VA: 0x230144C
	private void PlayChangeVFX() { }

	// RVA: 0x2300F70 Offset: 0x2300F70 VA: 0x2300F70
	private void ClearChangeVFX() { }

	// RVA: 0x230170C Offset: 0x230170C VA: 0x230170C
	private void ScheduleNextCDNIcon() { }

	// RVA: 0x2300D44 Offset: 0x2300D44 VA: 0x2300D44
	private void ClearCDNIconCarouselDelayCall() { }

	// RVA: 0x230184C Offset: 0x230184C VA: 0x230184C
	private void RefreshDiscountView() { }

	// RVA: 0x2301988 Offset: 0x2301988 VA: 0x2301988
	private void OnMysteryMallClick() { }

	// RVA: 0x2300C20 Offset: 0x2300C20 VA: 0x2300C20
	private void RefreshRedDot() { }

	// RVA: 0x2301C0C Offset: 0x2301C0C VA: 0x2301C0C
	public void RefreshMysteryMallEntrance() { }

	// RVA: 0x2301F28 Offset: 0x2301F28 VA: 0x2301F28
	public void ResetTipsContainer(bool isShow) { }

	// RVA: 0x2301FAC Offset: 0x2301FAC VA: 0x2301FAC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2302038 Offset: 0x2302038 VA: 0x2302038 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2302150 Offset: 0x2302150 VA: 0x2302150
	private void DelayCallCreateNormalVFX() { }

	// RVA: 0x230258C Offset: 0x230258C VA: 0x230258C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23027CC Offset: 0x23027CC VA: 0x23027CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x23028BC Offset: 0x23028BC VA: 0x23028BC
	private void <ScheduleNextCDNIcon>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x2302928 Offset: 0x2302928 VA: 0x2302928
	private void <DelayCallCreateNormalVFX>b__34_0() { }

	// RVA: 0x2302A58 Offset: 0x2302A58 VA: 0x2302A58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2302A60 Offset: 0x2302A60 VA: 0x2302A60
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17538
{

	// Fields
	public static readonly UILobbyV2MysteryMallBtnController.<>c <>9; // 0x0
	public static OnFinished <>9__30_0; // 0x8

	// Methods

	// RVA: 0x2302A68 Offset: 0x2302A68 VA: 0x2302A68
	private static void .cctor() { }

	// RVA: 0x2302ACC Offset: 0x2302ACC VA: 0x2302ACC
	public void .ctor() { }

	// RVA: 0x2302AD4 Offset: 0x2302AD4 VA: 0x2302AD4
	internal void <RefreshMysteryMallEntrance>b__30_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 17539
{

	// Fields
	public uint requestVersion; // 0x10
	public UILobbyV2MysteryMallBtnController <>4__this; // 0x18

	// Methods

	// RVA: 0x2301444 Offset: 0x2301444 VA: 0x2301444
	public void .ctor() { }

	// RVA: 0x2302B78 Offset: 0x2302B78 VA: 0x2302B78
	internal void <LoadCDNIcon>b__0() { }
}
