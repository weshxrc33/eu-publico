// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAnimationClipRepItem // TypeDefIndex: 13923
{

	// Fields
	public const int PROP_ID_NAME = -296000;
	public const int PROP_ID_LENGTH = -296001;
	public const int PROP_ID_SPEED = -296002;
	public const int PROP_ID_ISLOOP = -296003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnNameChangeEvent; // 0x18
	public Action<float> OnLengthChangeEvent; // 0x20
	public Action<float> OnSpeedChangeEvent; // 0x28
	public Action<bool> OnIsLoopChangeEvent; // 0x30
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <Length>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x44
	[CompilerGenerated]
	private bool <IsLoop>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public string Name { get; set; }
	public float Length { get; set; }
	public float Speed { get; set; }
	public bool IsLoop { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAA214 Offset: 0x6EAA214 VA: 0x6EAA214
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x6EAA21C Offset: 0x6EAA21C VA: 0x6EAA21C
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAA224 Offset: 0x6EAA224 VA: 0x6EAA224
	public float get_Length() { }

	[CompilerGenerated]
	// RVA: 0x6EAA22C Offset: 0x6EAA22C VA: 0x6EAA22C
	private void set_Length(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAA234 Offset: 0x6EAA234 VA: 0x6EAA234
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x6EAA23C Offset: 0x6EAA23C VA: 0x6EAA23C
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAA244 Offset: 0x6EAA244 VA: 0x6EAA244
	public bool get_IsLoop() { }

	[CompilerGenerated]
	// RVA: 0x6EAA24C Offset: 0x6EAA24C VA: 0x6EAA24C
	private void set_IsLoop(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAA254 Offset: 0x6EAA254 VA: 0x6EAA254
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAA25C Offset: 0x6EAA25C VA: 0x6EAA25C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAA264 Offset: 0x6EAA264 VA: 0x6EAA264
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAA44C Offset: 0x6EAA44C VA: 0x6EAA44C
	public void OnDestroy() { }

	// RVA: 0x6EAA574 Offset: 0x6EAA574 VA: 0x6EAA574
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
