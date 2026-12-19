// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarInfoListItemController : UIEasyListItemController // TypeDefIndex: 19757
{

	// Fields
	private uint m_DelayCallID; // 0xC8
	private uint m_AvatarID; // 0xCC
	private List<ResourceID> m_avatarRes; // 0xD0
	private bool m_NeedDownload; // 0xD8
	private UIAvatarInfoListItemView m_View; // 0xE0
	private AvatarProfile m_Profile; // 0xE8
	private UIModelEvoPass m_ModelEvoPass; // 0xF0
	private UIModelLoadout m_ModelLoadout; // 0xF8
	private UIChangeStatusController m_ChangeStatusCtrl; // 0x100
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x108
	private UINewDownloadInfoController m_DownloadCtrl; // 0x110

	// Properties
	public uint AvatarID { get; }

	// Methods

	// RVA: 0x2D31660 Offset: 0x2D31660 VA: 0x2D31660
	public uint get_AvatarID() { }

	// RVA: 0x2D316C0 Offset: 0x2D316C0 VA: 0x2D316C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D3176C Offset: 0x2D3176C VA: 0x2D3176C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D31E10 Offset: 0x2D31E10 VA: 0x2D31E10
	private void InitIconState() { }

	// RVA: 0x2D32028 Offset: 0x2D32028 VA: 0x2D32028 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D32318 Offset: 0x2D32318 VA: 0x2D32318
	private void OnLoveNodeUpdate(uint id) { }

	// RVA: 0x2D325FC Offset: 0x2D325FC VA: 0x2D325FC
	private void OnNewVFXChanged(uint id) { }

	// RVA: 0x2D32698 Offset: 0x2D32698 VA: 0x2D32698
	private void OnTopRightReposition() { }

	// RVA: 0x2D32958 Offset: 0x2D32958 VA: 0x2D32958 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2D332E4 Offset: 0x2D332E4 VA: 0x2D332E4
	private void SetTips() { }

	// RVA: 0x2D33170 Offset: 0x2D33170 VA: 0x2D33170
	private void SetAvatarIcon() { }

	// RVA: 0x2D32E20 Offset: 0x2D32E20 VA: 0x2D32E20
	private void SetTags() { }

	// RVA: 0x2D327A4 Offset: 0x2D327A4 VA: 0x2D327A4
	private CSSharedAvatarData GetChangeStatusAvatarData() { }

	// RVA: 0x2D32C48 Offset: 0x2D32C48 VA: 0x2D32C48
	private void SetAwakenIcon() { }

	// RVA: 0x2D2D20C Offset: 0x2D2D20C VA: 0x2D2D20C
	public void SetSmallIconGrid() { }

	// RVA: 0x2D3353C Offset: 0x2D3353C VA: 0x2D3353C
	private void CloseCountDownLabel() { }

	// RVA: 0x2D3369C Offset: 0x2D3369C VA: 0x2D3369C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2D33AB4 Offset: 0x2D33AB4 VA: 0x2D33AB4 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x2D33C68 Offset: 0x2D33C68 VA: 0x2D33C68 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2D33CF4 Offset: 0x2D33CF4 VA: 0x2D33CF4
	private uint GetAvatarID() { }

	// RVA: 0x2D33D54 Offset: 0x2D33D54 VA: 0x2D33D54
	private void OnPinHoverIn() { }

	// RVA: 0x2D33DD8 Offset: 0x2D33DD8 VA: 0x2D33DD8
	private void OnPinHoverOut() { }

	// RVA: 0x2D33E5C Offset: 0x2D33E5C VA: 0x2D33E5C
	private void OnNewCharacterGuide(uint data) { }

	// RVA: 0x2D3345C Offset: 0x2D3345C VA: 0x2D3345C
	private void CheckNewCharacterGuide() { }

	// RVA: 0x2D33F48 Offset: 0x2D33F48 VA: 0x2D33F48
	private void ShowNewCharacterVFX() { }

	// RVA: 0x2D341B0 Offset: 0x2D341B0 VA: 0x2D341B0
	private void SetNewCharacterIcon(bool isFemale) { }

	// RVA: 0x2D3427C Offset: 0x2D3427C VA: 0x2D3427C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2D34308 Offset: 0x2D34308 VA: 0x2D34308
	private object <OnUIInit>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x2D343A4 Offset: 0x2D343A4 VA: 0x2D343A4
	private object <OnUIInit>b__14_1() { }

	[CompilerGenerated]
	// RVA: 0x2D34440 Offset: 0x2D34440 VA: 0x2D34440
	private void <OnLoveNodeUpdate>b__17_0() { }

	// RVA: 0x2D3446C Offset: 0x2D3446C VA: 0x2D3446C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D34474 Offset: 0x2D34474 VA: 0x2D34474
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2D3447C Offset: 0x2D3447C VA: 0x2D3447C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2D34484 Offset: 0x2D34484 VA: 0x2D34484
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x2D3448C Offset: 0x2D3448C VA: 0x2D3448C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
