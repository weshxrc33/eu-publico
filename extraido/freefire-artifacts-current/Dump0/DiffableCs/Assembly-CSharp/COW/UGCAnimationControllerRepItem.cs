// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAnimationControllerRepItem // TypeDefIndex: 13925
{

	// Fields
	public const int PROP_ID_ATTACHTARGET = -297000;
	public const int PROP_ID_CURRENTSTATE = -297001;
	public const int PROP_ID_CURRENTCLIP = -297002;
	public const int PROP_ID_CURRENTCLIPPROGRESS = -297003;
	public const int PROP_ID_RESUUID = -297004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnAttachTargetChangeEvent; // 0x18
	public Action<string> OnCurrentStateChangeEvent; // 0x20
	public Action<string> OnCurrentClipChangeEvent; // 0x28
	public Action<float> OnCurrentClipProgressChangeEvent; // 0x30
	public Action<string> OnResUUIDChangeEvent; // 0x38
	[CompilerGenerated]
	private string <AttachTarget>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <CurrentState>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <CurrentClip>k__BackingField; // 0x50
	[CompilerGenerated]
	private float <CurrentClipProgress>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <ResUUID>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public string AttachTarget { get; set; }
	public string CurrentState { get; set; }
	public string CurrentClip { get; set; }
	public float CurrentClipProgress { get; set; }
	public string ResUUID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAAB6C Offset: 0x6EAAB6C VA: 0x6EAAB6C
	public string get_AttachTarget() { }

	[CompilerGenerated]
	// RVA: 0x6EAAB74 Offset: 0x6EAAB74 VA: 0x6EAAB74
	private void set_AttachTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAAB7C Offset: 0x6EAAB7C VA: 0x6EAAB7C
	public string get_CurrentState() { }

	[CompilerGenerated]
	// RVA: 0x6EAAB84 Offset: 0x6EAAB84 VA: 0x6EAAB84
	private void set_CurrentState(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAAB8C Offset: 0x6EAAB8C VA: 0x6EAAB8C
	public string get_CurrentClip() { }

	[CompilerGenerated]
	// RVA: 0x6EAAB94 Offset: 0x6EAAB94 VA: 0x6EAAB94
	private void set_CurrentClip(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAAB9C Offset: 0x6EAAB9C VA: 0x6EAAB9C
	public float get_CurrentClipProgress() { }

	[CompilerGenerated]
	// RVA: 0x6EAABA4 Offset: 0x6EAABA4 VA: 0x6EAABA4
	private void set_CurrentClipProgress(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAABAC Offset: 0x6EAABAC VA: 0x6EAABAC
	public string get_ResUUID() { }

	[CompilerGenerated]
	// RVA: 0x6EAABB4 Offset: 0x6EAABB4 VA: 0x6EAABB4
	private void set_ResUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAABBC Offset: 0x6EAABBC VA: 0x6EAABBC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAABC4 Offset: 0x6EAABC4 VA: 0x6EAABC4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAABCC Offset: 0x6EAABCC VA: 0x6EAABCC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAAE14 Offset: 0x6EAAE14 VA: 0x6EAAE14
	public void OnDestroy() { }

	// RVA: 0x6EAAF4C Offset: 0x6EAAF4C VA: 0x6EAAF4C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
