// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayerCCTRepItem // TypeDefIndex: 14082
{

	// Fields
	public const int PROP_ID_JUMPHEIGHT = -399000;
	public const int PROP_ID_MAXJUMPCOUNT = -399001;
	public const int PROP_ID_REMAINJUMPCOUNT = -399002;
	public const int PROP_ID_CANMOVEINAIR = -399003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnJumpHeightChangeEvent; // 0x18
	public Action<int> OnMaxJumpCountChangeEvent; // 0x20
	public Action<bool> OnCanMoveInAirChangeEvent; // 0x28
	[CompilerGenerated]
	private float <JumpHeight>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <MaxJumpCount>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <CanMoveInAir>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public float JumpHeight { get; set; }
	public int MaxJumpCount { get; set; }
	public bool CanMoveInAir { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777E63C Offset: 0x777E63C VA: 0x777E63C
	public float get_JumpHeight() { }

	[CompilerGenerated]
	// RVA: 0x777E644 Offset: 0x777E644 VA: 0x777E644
	private void set_JumpHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x777E64C Offset: 0x777E64C VA: 0x777E64C
	public int get_MaxJumpCount() { }

	[CompilerGenerated]
	// RVA: 0x777E654 Offset: 0x777E654 VA: 0x777E654
	private void set_MaxJumpCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x777E65C Offset: 0x777E65C VA: 0x777E65C
	public bool get_CanMoveInAir() { }

	[CompilerGenerated]
	// RVA: 0x777E664 Offset: 0x777E664 VA: 0x777E664
	private void set_CanMoveInAir(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777E66C Offset: 0x777E66C VA: 0x777E66C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777E674 Offset: 0x777E674 VA: 0x777E674
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777E67C Offset: 0x777E67C VA: 0x777E67C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777E830 Offset: 0x777E830 VA: 0x777E830
	public void OnDestroy() { }

	// RVA: 0x777E948 Offset: 0x777E948 VA: 0x777E948
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
