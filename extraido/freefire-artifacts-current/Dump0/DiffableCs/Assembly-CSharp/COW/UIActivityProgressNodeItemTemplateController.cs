// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityProgressNodeItemTemplateController : UIBaseController // TypeDefIndex: 15403
{

	// Fields
	[CompilerGenerated]
	private uint <TemplateGroupId>k__BackingField; // 0xAC
	private UIModelActivity m_Model; // 0xB0
	private UIActivityProgressNodeItemTemplateView m_View; // 0xB8
	public ClientActivityDesc m_Desc; // 0xC0
	private ActivityClientInfo m_Info; // 0xC8
	private UIStandardItemMiniController m_ItemController; // 0xD0
	private GameObject m_RewardGetEffect; // 0xD8
	private const float NormalItemRootScale = 0.9;
	private const float BigPrizeItemRootScale = 1;
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0xE0

	// Properties
	public uint TemplateGroupId { get; set; }
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19855F8 Offset: 0x19855F8 VA: 0x19855F8
	public uint get_TemplateGroupId() { }

	[CompilerGenerated]
	// RVA: 0x1985600 Offset: 0x1985600 VA: 0x1985600
	public void set_TemplateGroupId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1985608 Offset: 0x1985608 VA: 0x1985608
	public bool get_ShowModel() { }

	[CompilerGenerated]
	// RVA: 0x1985610 Offset: 0x1985610 VA: 0x1985610
	public void set_ShowModel(bool value) { }

	// RVA: 0x1985618 Offset: 0x1985618 VA: 0x1985618
	public static ResourceID GetResourceID() { }

	// RVA: 0x19856C4 Offset: 0x19856C4 VA: 0x19856C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19858B4 Offset: 0x19858B4 VA: 0x19858B4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1981710 Offset: 0x1981710 VA: 0x1981710
	public void RefreshDataInfo() { }

	// RVA: 0x197E0F8 Offset: 0x197E0F8 VA: 0x197E0F8
	public void SetViewData(ClientActivityDesc desc, bool isLast = false) { }

	// RVA: 0x1985A10 Offset: 0x1985A10 VA: 0x1985A10
	private void ApplyProgressBarSkin() { }

	// RVA: 0x1981BA8 Offset: 0x1981BA8 VA: 0x1981BA8
	public void RefreshItemState() { }

	// RVA: 0x1985CC4 Offset: 0x1985CC4 VA: 0x1985CC4
	private static void SetCdn(UINetworkTexture target, string url) { }

	// RVA: 0x1985E18 Offset: 0x1985E18 VA: 0x1985E18
	private void OnClickItem() { }

	// RVA: 0x1981A08 Offset: 0x1981A08 VA: 0x1981A08
	public void SetWidth(int width) { }

	// RVA: 0x19817A4 Offset: 0x19817A4 VA: 0x19817A4
	public uint GetCdtValue() { }

	// RVA: 0x1981998 Offset: 0x1981998 VA: 0x1981998
	public uint GetTaskData() { }

	// RVA: 0x1981694 Offset: 0x1981694 VA: 0x1981694
	public EActivity.State GetState() { }

	// RVA: 0x1981814 Offset: 0x1981814 VA: 0x1981814
	public void CalculateProgressValue(uint lastcdtValue) { }

	// RVA: 0x1986034 Offset: 0x1986034 VA: 0x1986034
	public void .ctor() { }

	// RVA: 0x19860BC Offset: 0x19860BC VA: 0x19860BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19860C4 Offset: 0x19860C4 VA: 0x19860C4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
