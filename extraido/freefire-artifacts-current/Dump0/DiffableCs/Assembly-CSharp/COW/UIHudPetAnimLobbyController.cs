// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPetAnimLobbyController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21760
{

	// Fields
	private bool m_NeedGameAssist; // 0xAA
	private UIHudPetAnimOpenPanelView m_View; // 0xB0
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0xB8
	private List<UINewDownloadInfoController> m_DownloaderList; // 0xC0
	private List<ResourceID> m_NeedDownloadResList; // 0xC8
	private PetInfo m_CurrentSelectPetInfo; // 0xD0
	private GameObject[] m_DesgarsMask; // 0xD8
	private int m_AnimCnt; // 0xE0
	private uint m_PetId; // 0xE4
	private Vector3 m_PetPosition; // 0xE8
	private bool m_UsePetPostion; // 0xF4
	private Vector3 m_PetAnimTransPosition; // 0xF8
	private bool m_HasAnims; // 0x104
	private bool m_Inited; // 0x105
	private UIGameAssistantLobbyBubbleController m_GameAssistantLobbyBubbleController; // 0x108
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0x110
	private UIModelRankingTips m_ModelRankingTips; // 0x118

	// Methods

	// RVA: 0x3781E18 Offset: 0x3781E18 VA: 0x3781E18
	public static ResourceID GetResourceID() { }

	// RVA: 0x3781EC4 Offset: 0x3781EC4 VA: 0x3781EC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3782214 Offset: 0x3782214 VA: 0x3782214
	public void SetData(uint petid, Vector3 petPosition, bool usePetPosition, Vector3 petAnimTransPosition, bool needGameAssist = true) { }

	// RVA: 0x3782404 Offset: 0x3782404 VA: 0x3782404
	private void ProcessGameAssistantEntry() { }

	// RVA: 0x3782724 Offset: 0x3782724 VA: 0x3782724
	private void Init() { }

	// RVA: 0x3782FBC Offset: 0x3782FBC VA: 0x3782FBC
	public void InitBtns(List<PetActionData> anims) { }

	// RVA: 0x3782ECC Offset: 0x3782ECC VA: 0x3782ECC
	public void UpdateCurrentSelectPetInfo(PetInfo info) { }

	// RVA: 0x3783A60 Offset: 0x3783A60 VA: 0x3783A60
	public void UpdateNeedDownloadResList() { }

	// RVA: 0x3783DE8 Offset: 0x3783DE8 VA: 0x3783DE8
	public void UpdateDownloaderList() { }

	// RVA: 0x3784268 Offset: 0x3784268 VA: 0x3784268
	public List<ResourceID> GetPetDownLoadRes(PetInfo petInfo) { }

	// RVA: 0x3783AE4 Offset: 0x3783AE4 VA: 0x3783AE4
	private void InitBtn(UIButton btn, UISprite sprite, PetActionData d, int slotId) { }

	// RVA: 0x3782DC4 Offset: 0x3782DC4 VA: 0x3782DC4
	public void HidePanel() { }

	// RVA: 0x3784574 Offset: 0x3784574 VA: 0x3784574
	private void OnClickAnim(PetActionData d, int slotId) { }

	// RVA: 0x3784BFC Offset: 0x3784BFC VA: 0x3784BFC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3784E24 Offset: 0x3784E24 VA: 0x3784E24 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3784EDC Offset: 0x3784EDC VA: 0x3784EDC Slot: 39
	public override void Show() { }

	// RVA: 0x3784F54 Offset: 0x3784F54 VA: 0x3784F54 Slot: 40
	public override void Hide() { }

	// RVA: 0x3784FCC Offset: 0x3784FCC VA: 0x3784FCC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3785044 Offset: 0x3785044 VA: 0x3785044
	public void .ctor() { }

	// RVA: 0x3785198 Offset: 0x3785198 VA: 0x3785198
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37851A0 Offset: 0x37851A0 VA: 0x37851A0
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x37851A8 Offset: 0x37851A8 VA: 0x37851A8
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x37851B0 Offset: 0x37851B0 VA: 0x37851B0
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 21758
{

	// Fields
	public PetActionData data; // 0x10

	// Methods

	// RVA: 0x3782E84 Offset: 0x3782E84 VA: 0x3782E84
	public void .ctor() { }

	// RVA: 0x37851B8 Offset: 0x37851B8 VA: 0x37851B8
	internal bool <Init>b__0(PetActionInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 21759
{

	// Fields
	public UIHudPetAnimLobbyController <>4__this; // 0x10
	public PetActionData d; // 0x18
	public int slotId; // 0x20

	// Methods

	// RVA: 0x378456C Offset: 0x378456C VA: 0x378456C
	public void .ctor() { }

	// RVA: 0x37851E8 Offset: 0x37851E8 VA: 0x37851E8
	internal void <InitBtn>b__0() { }
}
