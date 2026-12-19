// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAnimationControllerAbleRepItem // TypeDefIndex: 13924
{

	// Fields
	public const int PROP_ID_ANIMATIONCONTROLLERRESUUID = -314000;
	public const int PROP_ID_ANIMATIONCONTROLLER = -314001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnAnimationControllerResUUIDChangeEvent; // 0x18
	public Action<string> OnAnimationControllerChangeEvent; // 0x20
	[CompilerGenerated]
	private string <AnimationControllerResUUID>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <AnimationController>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public string AnimationControllerResUUID { get; set; }
	public string AnimationController { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAA728 Offset: 0x6EAA728 VA: 0x6EAA728
	public string get_AnimationControllerResUUID() { }

	[CompilerGenerated]
	// RVA: 0x6EAA730 Offset: 0x6EAA730 VA: 0x6EAA730
	private void set_AnimationControllerResUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAA738 Offset: 0x6EAA738 VA: 0x6EAA738
	public string get_AnimationController() { }

	[CompilerGenerated]
	// RVA: 0x6EAA740 Offset: 0x6EAA740 VA: 0x6EAA740
	private void set_AnimationController(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAA748 Offset: 0x6EAA748 VA: 0x6EAA748
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAA750 Offset: 0x6EAA750 VA: 0x6EAA750
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAA758 Offset: 0x6EAA758 VA: 0x6EAA758
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAA914 Offset: 0x6EAA914 VA: 0x6EAA914
	public void OnDestroy() { }

	// RVA: 0x6EAAA1C Offset: 0x6EAAA1C VA: 0x6EAAA1C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
