// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[AddComponentMenu("")]
internal class UIHudCatagoryRangeShopController : UIBaseController // TypeDefIndex: 38097
{

	// Fields
	protected UIHudCatagoryRangeShopView KCDACEHNBKE; // 0xB0
	private PHOGCHMHEOB NFBCCFBOMOC; // 0xB8
	private NIKCCCMBMHN NHDCDGBKOCG; // 0xC0
	private List<PHOGCHMHEOB> DHALIIAFGBG; // 0xC8
	private Vector2 EJBPGPNIEHE; // 0xD0
	private Vector2 CBGCNBDAMIF; // 0xD8
	private Vector2 NHJHEOCBMEA; // 0xE0
	private bool KFLEOLPAGKG; // 0xE8
	private uint DGFFKCOJGPA; // 0xEC
	private DAFEAIJNDPM AHDJBJAFMHA; // 0xF0
	private Vector3 HIKBFNLDFKO; // 0xF4
	private Vector3 IKINICGOKIB; // 0x100
	private Vector3 GLCENGMOMDK; // 0x10C
	private Vector3 IAJHANNPIPE; // 0x118
	private UIHudInGameShopItemDescController PFPHNMDJIKL; // 0x128
	private readonly Dictionary<uint, HashSet<uint>> DNGPNKABBPM; // 0x130
	private readonly HashSet<uint> HALJCCGHHJF; // 0x138
	private UIModelMatch GHLCNJMGNHJ; // 0x140
	private bool PLJPHNACPLP; // 0x148
	private int LJHGECPKJND; // 0x14C

	// Properties
	public uint MOIKEFKAOAF { get; }
	public DAFEAIJNDPM HGGMIMNHDGJ { get; }

	// Methods

	// RVA: 0x6E69118 Offset: 0x6E69118 VA: 0x6E69118
	public uint get_CurShopID() { }

	// RVA: 0x6E69178 Offset: 0x6E69178 VA: 0x6E69178
	public DAFEAIJNDPM get_CurItemShopType() { }

	// RVA: 0x6E691D8 Offset: 0x6E691D8 VA: 0x6E691D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x6E69284 Offset: 0x6E69284 VA: 0x6E69284 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6E69D64 Offset: 0x6E69D64 VA: 0x6E69D64 Slot: 56
	protected virtual void ConfigureView() { }

	// RVA: 0x6E69DC0 Offset: 0x6E69DC0 VA: 0x6E69DC0 Slot: 57
	protected virtual bool ShouldCreateItemDescController() { }

	// RVA: 0x6E69E68 Offset: 0x6E69E68 VA: 0x6E69E68 Slot: 58
	protected virtual bool UseTrainingShopEvents() { }

	// RVA: 0x6E69EC8 Offset: 0x6E69EC8 VA: 0x6E69EC8 Slot: 59
	protected virtual void OnCloseButtonClick() { }

	// RVA: 0x6E69F3C Offset: 0x6E69F3C VA: 0x6E69F3C Slot: 60
	protected virtual void InitTableTemplate() { }

	// RVA: 0x6E6A0C4 Offset: 0x6E6A0C4 VA: 0x6E6A0C4 Slot: 61
	protected virtual bool OnEscapeClick() { }

	// RVA: 0x6E6A160 Offset: 0x6E6A160 VA: 0x6E6A160 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x6E6A524 Offset: 0x6E6A524 VA: 0x6E6A524 Slot: 37
	protected override void SetControllerCursorEvent(Action GHKGNKKEIPN, Action BICBECBCGDN) { }

	// RVA: 0x6E6A71C Offset: 0x6E6A71C VA: 0x6E6A71C
	public void InitData(List<PHOGCHMHEOB> IHHHEOFDGNP, uint NHNBMOLHEPD, NIKCCCMBMHN KMGDHHIPDIO) { }

	// RVA: 0x6E6AB6C Offset: 0x6E6AB6C VA: 0x6E6AB6C
	private void IIMGBFPCCKO(UiHudRangeshopSelectedContext BHALEMFNGJN) { }

	// RVA: 0x6E6ABE0 Offset: 0x6E6ABE0 VA: 0x6E6ABE0
	private void IJGEOFFDBIP(uint GOJCKJGBIEC, uint MABGKNHOKKG) { }

	// RVA: 0x6E6AC84 Offset: 0x6E6AC84 VA: 0x6E6AC84
	private void OFKHAJPKBJM(uint MGLNGCPFCNP, uint GLPAPGFKFAI) { }

	// RVA: 0x6E6AE28 Offset: 0x6E6AE28 VA: 0x6E6AE28
	private void DEBCMKOEEOO(UiHudRangeshopShowHideWeaponTipContext BHALEMFNGJN) { }

	// RVA: 0x6E6AF2C Offset: 0x6E6AF2C VA: 0x6E6AF2C Slot: 62
	protected virtual void RefreshCatagory() { }

	// RVA: 0x6E6B5A0 Offset: 0x6E6B5A0 VA: 0x6E6B5A0 Slot: 63
	protected virtual void RefreshTab() { }

	// RVA: 0x6E6B3F4 Offset: 0x6E6B3F4 VA: 0x6E6B3F4
	private void IMDJMFJDNCE() { }

	// RVA: 0x6E6C250 Offset: 0x6E6C250 VA: 0x6E6C250 Slot: 64
	protected virtual void OnCatagorySelect(uint FLBGDLGEALD) { }

	// RVA: 0x6E6C9AC Offset: 0x6E6C9AC VA: 0x6E6C9AC Slot: 65
	protected virtual void OnTabSelect(uint BIBJKJNFOPA) { }

	// RVA: 0x6E6CB7C Offset: 0x6E6CB7C VA: 0x6E6CB7C Slot: 66
	protected virtual void OnPurChaseClicked() { }

	// RVA: 0x6E6D204 Offset: 0x6E6D204 VA: 0x6E6D204 Slot: 40
	public override void Hide() { }

	// RVA: 0x6E6D44C Offset: 0x6E6D44C VA: 0x6E6D44C
	private void JABGOODIDHF() { }

	// RVA: 0x6E6D518 Offset: 0x6E6D518 VA: 0x6E6D518 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x6E6D718 Offset: 0x6E6D718 VA: 0x6E6D718
	private void Update() { }

	// RVA: 0x6E6BB9C Offset: 0x6E6BB9C VA: 0x6E6BB9C
	private void AHEPMFMLGGM(List<uint> PEBAOENGNPP) { }

	// RVA: 0x6E6CA38 Offset: 0x6E6CA38 VA: 0x6E6CA38
	private void BBDNNFCNAHG(uint BIBJKJNFOPA) { }

	// RVA: 0x6E6D7E0 Offset: 0x6E6D7E0 VA: 0x6E6D7E0
	public bool ShouldShowTabNew(uint BIBJKJNFOPA) { }

	// RVA: 0x6E6D888 Offset: 0x6E6D888 VA: 0x6E6D888
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6E6DA60 Offset: 0x6E6DA60 VA: 0x6E6DA60
	private UITable2.IUITable2Item JEOPKKOFHPE() { }

	[CompilerGenerated]
	// RVA: 0x6E6DB14 Offset: 0x6E6DB14 VA: 0x6E6DB14
	private UITable2.IUITable2Item LPMIPMPCKNL() { }

	[CompilerGenerated]
	// RVA: 0x6E6DBC8 Offset: 0x6E6DBC8 VA: 0x6E6DBC8
	private UITable2.IUITable2Item PAPGMLICDDO() { }

	// RVA: 0x6E6DC7C Offset: 0x6E6DC7C VA: 0x6E6DC7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6E6DC84 Offset: 0x6E6DC84 VA: 0x6E6DC84
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x6E6DC8C Offset: 0x6E6DC8C VA: 0x6E6DC8C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x6E6DC94 Offset: 0x6E6DC94 VA: 0x6E6DC94
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IHJKKHJOPCC : IEasyList // TypeDefIndex: 38093
{

	// Fields
	private UIHudCatagoryRangeShopController APHCKJEAOHA; // 0x10

	// Methods

	// RVA: 0x6E69CFC Offset: 0x6E69CFC VA: 0x6E69CFC
	public void .ctor(UIHudCatagoryRangeShopController CPPADHGBCEG) { }

	// RVA: 0x6E6DC9C Offset: 0x6E6DC9C VA: 0x6E6DC9C Slot: 4
	public UIEasyListItemController OpenItemController(Transform DMNLKHIKMBH) { }

	// RVA: 0x6E6DE04 Offset: 0x6E6DE04 VA: 0x6E6DE04 Slot: 5
	public void CloseItemController(UIEasyListItemController KADDNFNLPOK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ONFJHHIFOCO : IEasyList // TypeDefIndex: 38094
{

	// Fields
	private UIHudCatagoryRangeShopController APHCKJEAOHA; // 0x10

	// Methods

	// RVA: 0x6E69D30 Offset: 0x6E69D30 VA: 0x6E69D30
	public void .ctor(UIHudCatagoryRangeShopController CPPADHGBCEG) { }

	// RVA: 0x6E6DE74 Offset: 0x6E6DE74 VA: 0x6E6DE74 Slot: 4
	public UIEasyListItemController OpenItemController(Transform DMNLKHIKMBH) { }

	// RVA: 0x6E6DFDC Offset: 0x6E6DFDC VA: 0x6E6DFDC Slot: 5
	public void CloseItemController(UIEasyListItemController KADDNFNLPOK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum FHANBIIKHFG // TypeDefIndex: 38095
{

	// Fields
	public int value__; // 0x0
	public const UIHudCatagoryRangeShopController.FHANBIIKHFG None = 0;
	public const UIHudCatagoryRangeShopController.FHANBIIKHFG Title = 1;
	public const UIHudCatagoryRangeShopController.FHANBIIKHFG ShopItem = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38096
{

	// Fields
	public static readonly UIHudCatagoryRangeShopController.<>c <>9; // 0x0
	public static Action <>9__35_0; // 0x8
	public static Action <>9__35_1; // 0x10
	public static Comparison<PHOGCHMHEOB> <>9__36_0; // 0x18

	// Methods

	// RVA: 0x6E6E04C Offset: 0x6E6E04C VA: 0x6E6E04C
	private static void .cctor() { }

	// RVA: 0x6E6E0B0 Offset: 0x6E6E0B0 VA: 0x6E6E0B0
	public void .ctor() { }

	// RVA: 0x6E6E0B8 Offset: 0x6E6E0B8 VA: 0x6E6E0B8
	internal void ECJFIAAFCKN() { }

	// RVA: 0x6E6E110 Offset: 0x6E6E110 VA: 0x6E6E110
	internal void MDOEHLFPJKE() { }

	// RVA: 0x6E6E168 Offset: 0x6E6E168 VA: 0x6E6E168
	internal int MMOGKGACLJD(PHOGCHMHEOB PEPEEBKDHDJ, PHOGCHMHEOB JBIJFIGOFMH) { }
}
