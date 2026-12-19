// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[AddComponentMenu("")]
public abstract class UIUGCBaseSelectorController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 38158
{

	// Fields
	public UIModelUGCResourceSelect.ETableType ContentType; // 0xF0
	protected UIModelUGCResourceSelect HOPPJPEHGEO; // 0xF8
	protected UGCAssetExplorer GIAAEMJHPGB; // 0x100
	protected UIModelOptionalDownload GPEOKMIEAFH; // 0x108
	protected UINewDownloadInfoController FPPNNPLGGLN; // 0x110
	protected GNLMCDANCJO ECODBJFAAMG; // 0x118
	protected List<GNLMCDANCJO> MNPIOBLMFKG; // 0x120
	private Action<string, int> FMCBGMIIJGI; // 0x128
	protected UGCSimpleDownloadTask PLFNJHOKAAI; // 0x130
	protected List<ResourceID> HJDLPMGKOAO; // 0x138
	protected List<UGCCustomLevelObjectEditorPackageInfo> HINMABKMEOM; // 0x140

	// Properties
	protected abstract GameObject KGDAGBDOIHD { get; }

	// Methods

	//  Slot: 82
	protected abstract GameObject LAFOHIJPFMC();

	// RVA: 0x6EA0EBC Offset: 0x6EA0EBC VA: 0x6EA0EBC
	public static void OpenSelector(UIModelUGCResourceSelect.ETableType NFGODEOKJDM, string JOIMNHCDDFA, Action<string, int> PKDILIFGKIM) { }

	// RVA: 0x6EA1398 Offset: 0x6EA1398 VA: 0x6EA1398 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6EA12E0 Offset: 0x6EA12E0 VA: 0x6EA12E0
	protected void COIIOOADEAO(UIModelUGCResourceSelect.ETableType NFGODEOKJDM, string JOIMNHCDDFA, Action<string, int> PKDILIFGKIM) { }

	// RVA: 0x6EA16E8 Offset: 0x6EA16E8 VA: 0x6EA16E8 Slot: 83
	protected virtual void EINKLFKBFJB(string JOIMNHCDDFA) { }

	//  Slot: 84
	protected abstract void EBJLAPOPOIM();

	// RVA: 0x6EA1924 Offset: 0x6EA1924 VA: 0x6EA1924 Slot: 85
	protected virtual void LICGIAPGFOE() { }

	// RVA: 0x6EA1DC8 Offset: 0x6EA1DC8 VA: 0x6EA1DC8 Slot: 86
	protected virtual void PKEEAGCGBCB() { }

	// RVA: 0x6EA14D8 Offset: 0x6EA14D8 VA: 0x6EA14D8
	protected void IMDJMFJDNCE() { }

	// RVA: 0x6EA2154 Offset: 0x6EA2154 VA: 0x6EA2154
	protected void GHDCCBKNICE(out int LBEJHOLCHHE, out float MEGEBMBCAIO, out float GNKGDMLLGOM) { }

	// RVA: 0x6EA2330 Offset: 0x6EA2330 VA: 0x6EA2330 Slot: 81
	public uint GetInterestedPropID(UIBaseModel CDHOHPLEAOL) { }

	// RVA: 0x6EA23BC Offset: 0x6EA23BC VA: 0x6EA23BC Slot: 87
	public virtual void OnDataChanged(UIBaseModel CDHOHPLEAOL, uint MONAMPNGPMI, object[] MKMFPEHLKJD) { }

	// RVA: 0x6EA24B0 Offset: 0x6EA24B0 VA: 0x6EA24B0 Slot: 88
	protected virtual bool PBLNAGBILGF() { }

	// RVA: 0x6EA2C74 Offset: 0x6EA2C74 VA: 0x6EA2C74 Slot: 89
	protected virtual void MFJCAMNDMNM(UGCSimpleDownloadTask ONKIGIAEHCO) { }

	// RVA: 0x6EA2F94 Offset: 0x6EA2F94 VA: 0x6EA2F94 Slot: 78
	public UIEasyListItemController OpenItemController(Transform DMNLKHIKMBH) { }

	// RVA: 0x6EA31B0 Offset: 0x6EA31B0 VA: 0x6EA31B0 Slot: 79
	public void CloseItemController(UIEasyListItemController KADDNFNLPOK) { }

	// RVA: 0x6EA3220 Offset: 0x6EA3220 VA: 0x6EA3220 Slot: 90
	public virtual void OnItemSelect(GNLMCDANCJO BHALEMFNGJN) { }

	// RVA: 0x6EA32AC Offset: 0x6EA32AC VA: 0x6EA32AC Slot: 91
	protected virtual void CKCLMCKNDKJ() { }

	// RVA: 0x6EA3308 Offset: 0x6EA3308 VA: 0x6EA3308 Slot: 92
	protected virtual void HJPMADHGFPB() { }

	// RVA: 0x6EA3394 Offset: 0x6EA3394 VA: 0x6EA3394
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6EA339C Offset: 0x6EA339C VA: 0x6EA339C
	private void AGBOLAOKJOB() { }

	// RVA: 0x6EA33D8 Offset: 0x6EA33D8 VA: 0x6EA33D8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class JCMHJGGBCCJ // TypeDefIndex: 38157
{

	// Fields
	public string JOIMNHCDDFA; // 0x10

	// Methods

	// RVA: 0x6EA191C Offset: 0x6EA191C VA: 0x6EA191C
	public void .ctor() { }

	// RVA: 0x6EA33E0 Offset: 0x6EA33E0 VA: 0x6EA33E0
	internal bool JFNHFMOJMOJ(GNLMCDANCJO BHALEMFNGJN) { }
}
