// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAnimationStateRepItem // TypeDefIndex: 13926
{

	// Fields
	public const int PROP_ID_NAME = -295000;
	public const int PROP_ID_ISLOOP = -295001;
	public const int PROP_ID_SPEED = -295002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnNameChangeEvent; // 0x18
	public Action<bool> OnIsLoopChangeEvent; // 0x20
	public Action<float> OnSpeedChangeEvent; // 0x28
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <IsLoop>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x3C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public string Name { get; set; }
	public bool IsLoop { get; set; }
	public float Speed { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAB140 Offset: 0x6EAB140 VA: 0x6EAB140
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x6EAB148 Offset: 0x6EAB148 VA: 0x6EAB148
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAB150 Offset: 0x6EAB150 VA: 0x6EAB150
	public bool get_IsLoop() { }

	[CompilerGenerated]
	// RVA: 0x6EAB158 Offset: 0x6EAB158 VA: 0x6EAB158
	private void set_IsLoop(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAB160 Offset: 0x6EAB160 VA: 0x6EAB160
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x6EAB168 Offset: 0x6EAB168 VA: 0x6EAB168
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAB170 Offset: 0x6EAB170 VA: 0x6EAB170
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAB178 Offset: 0x6EAB178 VA: 0x6EAB178
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAB180 Offset: 0x6EAB180 VA: 0x6EAB180
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAB344 Offset: 0x6EAB344 VA: 0x6EAB344
	public void OnDestroy() { }

	// RVA: 0x6EAB45C Offset: 0x6EAB45C VA: 0x6EAB45C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
