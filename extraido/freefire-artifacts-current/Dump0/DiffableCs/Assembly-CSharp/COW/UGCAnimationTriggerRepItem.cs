// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAnimationTriggerRepItem // TypeDefIndex: 13927
{

	// Fields
	public const int PROP_ID_ISCENTERPOS = -364000;
	public const int PROP_ID_LOOP = -364001;
	public const int PROP_ID_CLIP = -364002;
	public const int PROP_ID_ISAUTOPLAY = -364003;
	public const int PROP_ID_ISCUSTOMEMOTE = -364004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnIsCenterPosChangeEvent; // 0x18
	public Action<bool> OnLoopChangeEvent; // 0x20
	public Action<string> OnClipChangeEvent; // 0x28
	public Action<bool> OnIsAutoPlayChangeEvent; // 0x30
	public Action<bool> OnIsCustomEmoteChangeEvent; // 0x38
	[CompilerGenerated]
	private bool <IsCenterPos>k__BackingField; // 0x40
	[CompilerGenerated]
	private bool <Loop>k__BackingField; // 0x41
	[CompilerGenerated]
	private string <Clip>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <IsAutoPlay>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <IsCustomEmote>k__BackingField; // 0x51
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public bool IsCenterPos { get; set; }
	public bool Loop { get; set; }
	public string Clip { get; set; }
	public bool IsAutoPlay { get; set; }
	public bool IsCustomEmote { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAB5E4 Offset: 0x6EAB5E4 VA: 0x6EAB5E4
	public bool get_IsCenterPos() { }

	[CompilerGenerated]
	// RVA: 0x6EAB5EC Offset: 0x6EAB5EC VA: 0x6EAB5EC
	private void set_IsCenterPos(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAB5F4 Offset: 0x6EAB5F4 VA: 0x6EAB5F4
	public bool get_Loop() { }

	[CompilerGenerated]
	// RVA: 0x6EAB5FC Offset: 0x6EAB5FC VA: 0x6EAB5FC
	private void set_Loop(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAB604 Offset: 0x6EAB604 VA: 0x6EAB604
	public string get_Clip() { }

	[CompilerGenerated]
	// RVA: 0x6EAB60C Offset: 0x6EAB60C VA: 0x6EAB60C
	private void set_Clip(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAB614 Offset: 0x6EAB614 VA: 0x6EAB614
	public bool get_IsAutoPlay() { }

	[CompilerGenerated]
	// RVA: 0x6EAB61C Offset: 0x6EAB61C VA: 0x6EAB61C
	private void set_IsAutoPlay(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAB624 Offset: 0x6EAB624 VA: 0x6EAB624
	public bool get_IsCustomEmote() { }

	[CompilerGenerated]
	// RVA: 0x6EAB62C Offset: 0x6EAB62C VA: 0x6EAB62C
	private void set_IsCustomEmote(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAB634 Offset: 0x6EAB634 VA: 0x6EAB634
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAB63C Offset: 0x6EAB63C VA: 0x6EAB63C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAB644 Offset: 0x6EAB644 VA: 0x6EAB644
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAB850 Offset: 0x6EAB850 VA: 0x6EAB850
	public void OnDestroy() { }

	// RVA: 0x6EAB988 Offset: 0x6EAB988 VA: 0x6EAB988
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
