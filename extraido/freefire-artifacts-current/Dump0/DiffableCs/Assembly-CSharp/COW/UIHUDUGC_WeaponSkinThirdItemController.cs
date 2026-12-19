// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_WeaponSkinThirdItemController : UIWeaponSkinMenuThirdItemController, IUIHUDUGC_AvatarVaultDownloadItem // TypeDefIndex: 19396
{

	// Fields
	private UINewDownloadInfoController m_DownloadCtrl; // 0x128
	private UINewVaultItemViewData m_DownloadData; // 0x130
	private readonly List<ResourceID> m_NeedDownloadRes; // 0x138

	// Properties
	protected override bool ShowIconDownloadIndicator { get; }

	// Methods

	// RVA: 0x2B97F34 Offset: 0x2B97F34 VA: 0x2B97F34
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B97F80 Offset: 0x2B97F80 VA: 0x2B97F80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B98090 Offset: 0x2B98090 VA: 0x2B98090
	private void OnWeaponSkinTap() { }

	// RVA: 0x2B981FC Offset: 0x2B981FC VA: 0x2B981FC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2B98520 Offset: 0x2B98520 VA: 0x2B98520 Slot: 67
	protected override bool get_ShowIconDownloadIndicator() { }

	// RVA: 0x2B98334 Offset: 0x2B98334 VA: 0x2B98334 Slot: 70
	public void RefreshItemDownloadCtrl() { }

	// RVA: 0x2B9857C Offset: 0x2B9857C VA: 0x2B9857C
	private void OnDownloadClick() { }

	// RVA: 0x2B98608 Offset: 0x2B98608 VA: 0x2B98608 Slot: 66
	protected override void RefreshEquipmentState() { }

	// RVA: 0x2B987C8 Offset: 0x2B987C8 VA: 0x2B987C8 Slot: 68
	protected override void OnItemUpdate(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x2B98844 Offset: 0x2B98844 VA: 0x2B98844 Slot: 69
	protected override void OnWeaponSkinSelected() { }

	// RVA: 0x2B98980 Offset: 0x2B98980 VA: 0x2B98980
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B98A0C Offset: 0x2B98A0C VA: 0x2B98A0C
	private UINewDownloadInfoController <RefreshItemDownloadCtrl>b__9_0() { }

	// RVA: 0x2B98AB0 Offset: 0x2B98AB0 VA: 0x2B98AB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B98AB8 Offset: 0x2B98AB8 VA: 0x2B98AB8
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x2B98AC0 Offset: 0x2B98AC0 VA: 0x2B98AC0
	public bool <>iFixBaseProxy_get_ShowIconDownloadIndicator() { }

	// RVA: 0x2B98AC8 Offset: 0x2B98AC8 VA: 0x2B98AC8
	public void <>iFixBaseProxy_RefreshEquipmentState() { }

	// RVA: 0x2B98AD0 Offset: 0x2B98AD0 VA: 0x2B98AD0
	public void <>iFixBaseProxy_OnItemUpdate(UiCollectionCommonUpdateContext P0) { }

	// RVA: 0x2B98AD8 Offset: 0x2B98AD8 VA: 0x2B98AD8
	public void <>iFixBaseProxy_OnWeaponSkinSelected() { }
}
