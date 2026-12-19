// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILegendClothVaultSlotItemController : UIPopupWindowController // TypeDefIndex: 22499
{

	// Fields
	private UILegendClothVaultSlotItemView m_View; // 0xF0
	private UIModelAvatarBase.EWardrobeType m_WardrobeType; // 0xF8
	private LegendClothVaultPageType m_PageType; // 0xFC
	private Color m_WearingColor; // 0x100
	private Color m_NotWearingColor; // 0x110
	private const uint InvalidClothId = 0;
	[CompilerGenerated]
	private uint <ClothId>k__BackingField; // 0x120
	[CompilerGenerated]
	private int <Level>k__BackingField; // 0x124
	[CompilerGenerated]
	private bool <IsWearing>k__BackingField; // 0x128
	private bool m_IsGenderValid; // 0x129

	// Properties
	public uint ClothId { get; set; }
	public int Level { get; set; }
	public bool IsWearing { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3B2E1A0 Offset: 0x3B2E1A0 VA: 0x3B2E1A0
	public uint get_ClothId() { }

	[CompilerGenerated]
	// RVA: 0x3B2E1A8 Offset: 0x3B2E1A8 VA: 0x3B2E1A8
	private void set_ClothId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x3B2E1B0 Offset: 0x3B2E1B0 VA: 0x3B2E1B0
	public int get_Level() { }

	[CompilerGenerated]
	// RVA: 0x3B2E1B8 Offset: 0x3B2E1B8 VA: 0x3B2E1B8
	private void set_Level(int value) { }

	[CompilerGenerated]
	// RVA: 0x3B2E1C0 Offset: 0x3B2E1C0 VA: 0x3B2E1C0
	public bool get_IsWearing() { }

	[CompilerGenerated]
	// RVA: 0x3B2E1C8 Offset: 0x3B2E1C8 VA: 0x3B2E1C8
	private void set_IsWearing(bool value) { }

	// RVA: 0x3B2E1D0 Offset: 0x3B2E1D0 VA: 0x3B2E1D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B2E27C Offset: 0x3B2E27C VA: 0x3B2E27C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B2E510 Offset: 0x3B2E510 VA: 0x3B2E510 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B2E574 Offset: 0x3B2E574 VA: 0x3B2E574
	public void SetData(UIModelAvatarBase.EWardrobeType wardrobeType, uint clothId, int level = -1) { }

	// RVA: 0x3B2E998 Offset: 0x3B2E998 VA: 0x3B2E998
	public void SetPageType(LegendClothVaultPageType pageType) { }

	// RVA: 0x3B2EA6C Offset: 0x3B2EA6C VA: 0x3B2EA6C
	private void OnClickBtnChoose() { }

	// RVA: 0x3B2EDF8 Offset: 0x3B2EDF8 VA: 0x3B2EDF8
	private void OnClickBtnCancel() { }

	// RVA: 0x3B2E5FC Offset: 0x3B2E5FC VA: 0x3B2E5FC
	public void RefreshView() { }

	// RVA: 0x3B2EF4C Offset: 0x3B2EF4C VA: 0x3B2EF4C
	public void SetIsGenderValid(bool isGenderValid) { }

	// RVA: 0x3B2ED98 Offset: 0x3B2ED98 VA: 0x3B2ED98
	public void SetIsWearing(bool isWearing) { }

	// RVA: 0x3B2EFAC Offset: 0x3B2EFAC VA: 0x3B2EFAC
	public void SetSlotBgRotate(UIModelAvatarBase.EWardrobeType wardrobeType) { }

	// RVA: 0x3B2F09C Offset: 0x3B2F09C VA: 0x3B2F09C
	public void .ctor() { }

	// RVA: 0x3B2F0B4 Offset: 0x3B2F0B4 VA: 0x3B2F0B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B2F0BC Offset: 0x3B2F0BC VA: 0x3B2F0BC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
