// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIVeteranV3ProgressItemController : UIBaseController // TypeDefIndex: 23983
{

	// Fields
	private UIVeteranV3ProgressItemView m_View; // 0xB0
	private UIModelVeteran m_ModelVeteran; // 0xB8
	private VeteranAwardDesc m_veteranAwardDesc; // 0xC0
	private UIVeteranV3AwardItemController m_AwardItemCtrl; // 0xC8
	private int m_LevelID; // 0xD0
	private uint m_CurProgress; // 0xD4
	private const string REACHED_LABELBG_SPRITENAME = "FF_UI_Veteran_barNo02";
	private const string UNREACHED_LABELBG_SPRITENAME = "FF_UI_Veteran_barNo01";

	// Methods

	// RVA: 0x4215B24 Offset: 0x4215B24 VA: 0x4215B24
	public static ResourceID GetResourceID() { }

	// RVA: 0x4215BD0 Offset: 0x4215BD0 VA: 0x4215BD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4215F04 Offset: 0x4215F04 VA: 0x4215F04 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4215F68 Offset: 0x4215F68 VA: 0x4215F68
	private void OnClickItem() { }

	// RVA: 0x42160C8 Offset: 0x42160C8 VA: 0x42160C8
	private void LoadStaticContent() { }

	// RVA: 0x4216418 Offset: 0x4216418 VA: 0x4216418
	private void RefreshDynamicContent() { }

	// RVA: 0x4216808 Offset: 0x4216808 VA: 0x4216808
	private void RefreshView() { }

	// RVA: 0x421674C Offset: 0x421674C VA: 0x421674C
	private void SetCanClaimState() { }

	// RVA: 0x4215E7C Offset: 0x4215E7C VA: 0x4215E7C
	private void SetGameObjectActive(VFXCreateHelper go, bool isActive) { }

	// RVA: 0x421178C Offset: 0x421178C VA: 0x421178C
	public void SetViewData(VeteranAwardDesc veteranAwardDesc, int level) { }

	// RVA: 0x421218C Offset: 0x421218C VA: 0x421218C
	public void OnSelect() { }

	// RVA: 0x4212068 Offset: 0x4212068 VA: 0x4212068
	public void OnCancelSelect() { }

	// RVA: 0x421181C Offset: 0x421181C VA: 0x421181C
	public void HideProgressLabel() { }

	// RVA: 0x421688C Offset: 0x421688C VA: 0x421688C
	public void .ctor() { }

	// RVA: 0x4216914 Offset: 0x4216914 VA: 0x4216914
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x421691C Offset: 0x421691C VA: 0x421691C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
