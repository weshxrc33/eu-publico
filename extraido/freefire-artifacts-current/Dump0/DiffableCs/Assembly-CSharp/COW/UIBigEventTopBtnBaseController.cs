// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventTopBtnBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15474
{

	// Fields
	private UIBigEventTopBtnBaseView m_View; // 0xB0
	protected BigEventTopBtnData m_TopBtnData; // 0xB8
	protected EventDelegate.Callback m_OnBtnClose; // 0xC0
	private UIModelBigEvent m_ModelBigEvent; // 0xC8
	public uint SugarTokenCacheNum; // 0xD0
	protected Action<uint, Vector3> mOnClickTokenCallback; // 0xD8

	// Properties
	public UIBigEventTopBtnBaseView BaseView { get; set; }

	// Methods

	// RVA: 0x19E4874 Offset: 0x19E4874 VA: 0x19E4874
	public UIBigEventTopBtnBaseView get_BaseView() { }

	// RVA: 0x19E4984 Offset: 0x19E4984 VA: 0x19E4984
	public void set_BaseView(UIBigEventTopBtnBaseView value) { }

	// RVA: 0x19E49EC Offset: 0x19E49EC VA: 0x19E49EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19E4AFC Offset: 0x19E4AFC VA: 0x19E4AFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19E4B68 Offset: 0x19E4B68 VA: 0x19E4B68
	public void SetViewData(BigEventTopBtnData topBtnData, EventDelegate.Callback onBtnClose, Action<uint, Vector3> tokenTipsCallback) { }

	// RVA: 0x19E50F0 Offset: 0x19E50F0 VA: 0x19E50F0
	private void InitTokenBtn(uint tokenId, UISprite tokenSprite, UIButton btnToken, UILabel tokenCount, Transform tipPos) { }

	// RVA: 0x19E54EC Offset: 0x19E54EC VA: 0x19E54EC Slot: 58
	public virtual uint GetTokenCount(uint tokenId) { }

	// RVA: 0x19E5558 Offset: 0x19E5558 VA: 0x19E5558 Slot: 59
	public virtual string GetTokenClickSoundId() { }

	// RVA: 0x19E55D8 Offset: 0x19E55D8 VA: 0x19E55D8
	private void OnTokenTipClick(uint tokinId, Transform trans) { }

	// RVA: 0x19E5884 Offset: 0x19E5884 VA: 0x19E5884
	private void OnGoPosBtnClick() { }

	// RVA: 0x19E5AFC Offset: 0x19E5AFC VA: 0x19E5AFC Slot: 60
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19E5B80 Offset: 0x19E5B80 VA: 0x19E5B80 Slot: 61
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19E5C4C Offset: 0x19E5C4C VA: 0x19E5C4C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19E5CD4 Offset: 0x19E5CD4 VA: 0x19E5CD4
	private void <SetViewData>b__11_0() { }

	// RVA: 0x19E5CD8 Offset: 0x19E5CD8 VA: 0x19E5CD8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19E5CE0 Offset: 0x19E5CE0 VA: 0x19E5CE0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 15473
{

	// Fields
	public UIBigEventTopBtnBaseController <>4__this; // 0x10
	public uint tokenId; // 0x18
	public Transform tipPos; // 0x20

	// Methods

	// RVA: 0x19E54E4 Offset: 0x19E54E4 VA: 0x19E54E4
	public void .ctor() { }

	// RVA: 0x19E5CE8 Offset: 0x19E5CE8 VA: 0x19E5CE8
	internal void <InitTokenBtn>b__0() { }
}
