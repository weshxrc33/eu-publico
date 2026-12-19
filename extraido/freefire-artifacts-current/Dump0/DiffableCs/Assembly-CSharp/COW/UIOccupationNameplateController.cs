// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIOccupationNameplateController : UIBaseController // TypeDefIndex: 22903
{

	// Fields
	private UIOccupationNameplateView m_View; // 0xB0
	private NameplateViewData m_Data; // 0xB8
	private List<UILabel> m_TitleLabel; // 0xC0
	private List<UILabel> m_ValueLabel; // 0xC8
	private bool m_IsExtend; // 0xD0
	private const int SHRINK_DEPTH = 2;
	private const int EXTEND_DEPTH = 3;
	[CompilerGenerated]
	private bool <HasPosConflict>k__BackingField; // 0xD1

	// Properties
	public bool IsExtend { get; }
	public bool HasPosConflict { get; set; }

	// Methods

	// RVA: 0x3D1B8D4 Offset: 0x3D1B8D4 VA: 0x3D1B8D4
	public bool get_IsExtend() { }

	[CompilerGenerated]
	// RVA: 0x3D1B934 Offset: 0x3D1B934 VA: 0x3D1B934
	public bool get_HasPosConflict() { }

	[CompilerGenerated]
	// RVA: 0x3D1B93C Offset: 0x3D1B93C VA: 0x3D1B93C
	public void set_HasPosConflict(bool value) { }

	// RVA: 0x3D1B944 Offset: 0x3D1B944 VA: 0x3D1B944
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D1B9F0 Offset: 0x3D1B9F0 VA: 0x3D1B9F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D1C08C Offset: 0x3D1C08C VA: 0x3D1C08C
	public void SetViewData(NameplateViewData data, bool needReverseBG, Vector3 extendPos) { }

	// RVA: 0x3D1C6F8 Offset: 0x3D1C6F8 VA: 0x3D1C6F8
	private void ReverseBGSprite() { }

	// RVA: 0x3D1C7E0 Offset: 0x3D1C7E0 VA: 0x3D1C7E0 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3D1C90C Offset: 0x3D1C90C VA: 0x3D1C90C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3D1CA74 Offset: 0x3D1CA74 VA: 0x3D1CA74
	public void ClickShrinkBtnByID(uint id) { }

	// RVA: 0x3D1CB44 Offset: 0x3D1CB44 VA: 0x3D1CB44
	private void OnShrinkBtnClick() { }

	// RVA: 0x3D1CD54 Offset: 0x3D1CD54 VA: 0x3D1CD54
	public void ShowExtendStyle() { }

	// RVA: 0x3D1CE7C Offset: 0x3D1CE7C VA: 0x3D1CE7C
	private void OnExtendBtnClick() { }

	// RVA: 0x3D1CED8 Offset: 0x3D1CED8 VA: 0x3D1CED8
	public void OnNameplatesCilcked(uint id) { }

	// RVA: 0x3D1D040 Offset: 0x3D1D040 VA: 0x3D1D040
	public void PlayShrinkAnim() { }

	// RVA: 0x3D1D16C Offset: 0x3D1D16C VA: 0x3D1D16C
	public Vector3 GetExtendPos() { }

	// RVA: 0x3D1D1E8 Offset: 0x3D1D1E8 VA: 0x3D1D1E8
	public void .ctor() { }

	// RVA: 0x3D1D270 Offset: 0x3D1D270 VA: 0x3D1D270
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D1D278 Offset: 0x3D1D278 VA: 0x3D1D278
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3D1D280 Offset: 0x3D1D280 VA: 0x3D1D280
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
