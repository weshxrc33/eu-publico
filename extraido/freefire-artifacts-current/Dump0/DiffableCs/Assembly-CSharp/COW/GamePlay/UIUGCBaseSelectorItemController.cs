// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[AddComponentMenu("")]
internal abstract class UIUGCBaseSelectorItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 38168
{

	// Fields
	protected GNLMCDANCJO CPCMHOOEHPD; // 0xC8
	protected UIUGCBaseSelectorController BCNIPNCIHGA; // 0xD0
	protected UINewDownloadInfoController FPPNNPLGGLN; // 0xD8
	protected UIModelOptionalDownload GPEOKMIEAFH; // 0xE0
	protected UGCSimpleDownloadTask PLFNJHOKAAI; // 0xE8
	protected List<ResourceID> HJDLPMGKOAO; // 0xF0
	protected UGCCustomLevelObjectEditorPackageInfo HODAGEFFHID; // 0xF8

	// Properties
	protected abstract UISprite OGPJAKIPNEG { get; }

	// Methods

	//  Slot: 66
	protected abstract UISprite JKIDOKNBCLI();

	// RVA: 0x6EB6564 Offset: 0x6EB6564 VA: 0x6EB6564 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6EB6640 Offset: 0x6EB6640 VA: 0x6EB6640 Slot: 56
	public override void SetViewData(object BHALEMFNGJN, int CFMGNBEFKGO) { }

	//  Slot: 67
	protected abstract void DFAAPIAOCLE();

	// RVA: 0x6EB68B0 Offset: 0x6EB68B0 VA: 0x6EB68B0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x6EB6A2C Offset: 0x6EB6A2C VA: 0x6EB6A2C Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x6EB6B18 Offset: 0x6EB6B18 VA: 0x6EB6B18 Slot: 68
	public virtual void OnDataChanged(UIBaseModel CDHOHPLEAOL, uint MONAMPNGPMI, object[] MKMFPEHLKJD) { }

	// RVA: 0x6EB6C0C Offset: 0x6EB6C0C VA: 0x6EB6C0C Slot: 69
	protected virtual void LICGIAPGFOE() { }

	// RVA: 0x6EB6C74 Offset: 0x6EB6C74 VA: 0x6EB6C74 Slot: 70
	protected virtual void NHJGJNLGIOH() { }

	// RVA: 0x6EB6E30 Offset: 0x6EB6E30 VA: 0x6EB6E30 Slot: 71
	protected virtual bool PBLNAGBILGF() { }

	// RVA: 0x6EB7350 Offset: 0x6EB7350 VA: 0x6EB7350 Slot: 72
	protected virtual void MFJCAMNDMNM(UGCSimpleDownloadTask ONKIGIAEHCO) { }

	// RVA: 0x6EB7670 Offset: 0x6EB7670 VA: 0x6EB7670 Slot: 65
	public uint GetInterestedPropID(UIBaseModel CDHOHPLEAOL) { }

	// RVA: 0x6EB76FC Offset: 0x6EB76FC VA: 0x6EB76FC
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6EB7704 Offset: 0x6EB7704 VA: 0x6EB7704
	private void FMNCOOOFKAJ() { }

	// RVA: 0x6EB7740 Offset: 0x6EB7740 VA: 0x6EB7740
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6EB7748 Offset: 0x6EB7748 VA: 0x6EB7748
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x6EB7750 Offset: 0x6EB7750 VA: 0x6EB7750
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
