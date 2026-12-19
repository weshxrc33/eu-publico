// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewPlayerV3TrainingCenterTabController : UIBaseController // TypeDefIndex: 18128
{

	// Fields
	private const string SkillIcon = "TrainingCenter_Icon_abilities";
	private const string SkillIconSelected = "TrainingCenter_Icon_abilities_01";
	private const string TechniqueIcon = "TrainingCenter_Icon_maehanics";
	private const string TechniqueIconSelected = "TrainingCenter_Icon_maehanics_01";
	private const string PropIcon = "TrainingCenter_Icon_utility";
	private const string PropIconSelected = "TrainingCenter_Icon_utility_01";
	private UINewPlayerV3TrainingCenterTabView m_View; // 0xB0
	private StandardTabItemViewData m_Data; // 0xB8
	private Action<int> m_OnClick; // 0xC0
	private int m_TabIndex; // 0xC8

	// Methods

	// RVA: 0x264B630 Offset: 0x264B630 VA: 0x264B630
	public static ResourceID GetResourceID() { }

	// RVA: 0x264B6E4 Offset: 0x264B6E4 VA: 0x264B6E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x264B918 Offset: 0x264B918 VA: 0x264B918
	public void InitTabView(StandardTabItemViewData data, int tabIndex, Action<int> onClick) { }

	// RVA: 0x264BDA0 Offset: 0x264BDA0 VA: 0x264BDA0
	public bool CanClick() { }

	// RVA: 0x264BE28 Offset: 0x264BE28 VA: 0x264BE28
	public void OnTabClick() { }

	// RVA: 0x264BAD8 Offset: 0x264BAD8 VA: 0x264BAD8
	public void UpdateSelectState(bool isSelect) { }

	// RVA: 0x264C17C Offset: 0x264C17C VA: 0x264C17C
	private string GetIconSpriteName(bool isSelect) { }

	// RVA: 0x264BC28 Offset: 0x264BC28 VA: 0x264BC28
	public void CheckTipButton() { }

	// RVA: 0x264C3F4 Offset: 0x264C3F4 VA: 0x264C3F4
	public void .ctor() { }

	// RVA: 0x264C47C Offset: 0x264C47C VA: 0x264C47C
	public void <>iFixBaseProxy_OnUIInit() { }
}
