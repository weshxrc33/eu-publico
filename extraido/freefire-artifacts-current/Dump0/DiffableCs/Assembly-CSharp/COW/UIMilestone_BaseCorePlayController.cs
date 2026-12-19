// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIMilestone_BaseCorePlayController : UIBaseController // TypeDefIndex: 14986
{

	// Fields
	protected UIModelBigEvent_Milestone m_UIModelMilestone; // 0xB0
	protected int m_SpineRunSound; // 0xB8
	[CompilerGenerated]
	private bool <isPlaying>k__BackingField; // 0xBC

	// Properties
	public bool isPlaying { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x17FA858 Offset: 0x17FA858 VA: 0x17FA858
	public bool get_isPlaying() { }

	[CompilerGenerated]
	// RVA: 0x17FA860 Offset: 0x17FA860 VA: 0x17FA860
	protected void set_isPlaying(bool value) { }

	// RVA: 0x17F8A50 Offset: 0x17F8A50 VA: 0x17F8A50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17F9260 Offset: 0x17F9260 VA: 0x17F9260 Slot: 32
	protected override void OnUIDestory() { }

	//  Slot: 56
	public abstract float PlayEnterAnim();

	//  Slot: 57
	public abstract void InitSetting();

	//  Slot: 58
	public abstract float PlayFirstInAnim();

	//  Slot: 59
	public abstract void InitInfo();

	//  Slot: 60
	public abstract bool PlayMileageAccAnim(uint mileage, Action callback);

	//  Slot: 61
	public abstract bool SkipAnim();

	//  Slot: 62
	public abstract void RefershRegionBackground();

	// RVA: 0x17FA638 Offset: 0x17FA638 VA: 0x17FA638
	protected void .ctor() { }

	// RVA: 0x17FA868 Offset: 0x17FA868 VA: 0x17FA868
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17FA870 Offset: 0x17FA870 VA: 0x17FA870
	public void <>iFixBaseProxy_OnUIDestory() { }
}
