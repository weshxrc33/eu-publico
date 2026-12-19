// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAvatarAbleRepItem // TypeDefIndex: 13930
{

	// Fields
	public const int PROP_ID_AVATARRESUUID = -327000;
	public const int PROP_ID_PARTVISABLEMASK1 = -327001;
	public const int PROP_ID_PARTVISABLEMASK2 = -327002;
	public const int PROP_ID_PARTVISABLEMASK3 = -327003;
	public const int PROP_ID_PARTVISABLEMASK4 = -327004;
	public const int PROP_ID_FFAVATARID = -327005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnAvatarResUUIDChangeEvent; // 0x18
	public Action<int> OnPartVisableMask1ChangeEvent; // 0x20
	public Action<int> OnPartVisableMask2ChangeEvent; // 0x28
	public Action<int> OnPartVisableMask3ChangeEvent; // 0x30
	public Action<int> OnPartVisableMask4ChangeEvent; // 0x38
	public Action<int> OnFFAvatarIDChangeEvent; // 0x40
	[CompilerGenerated]
	private string <AvatarResUUID>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <PartVisableMask1>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <PartVisableMask2>k__BackingField; // 0x54
	[CompilerGenerated]
	private int <PartVisableMask3>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <PartVisableMask4>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <FFAvatarID>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public string AvatarResUUID { get; set; }
	public int PartVisableMask1 { get; set; }
	public int PartVisableMask2 { get; set; }
	public int PartVisableMask3 { get; set; }
	public int PartVisableMask4 { get; set; }
	public int FFAvatarID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EACE40 Offset: 0x6EACE40 VA: 0x6EACE40
	public string get_AvatarResUUID() { }

	[CompilerGenerated]
	// RVA: 0x6EACE48 Offset: 0x6EACE48 VA: 0x6EACE48
	private void set_AvatarResUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EACE50 Offset: 0x6EACE50 VA: 0x6EACE50
	public int get_PartVisableMask1() { }

	[CompilerGenerated]
	// RVA: 0x6EACE58 Offset: 0x6EACE58 VA: 0x6EACE58
	private void set_PartVisableMask1(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EACE60 Offset: 0x6EACE60 VA: 0x6EACE60
	public int get_PartVisableMask2() { }

	[CompilerGenerated]
	// RVA: 0x6EACE68 Offset: 0x6EACE68 VA: 0x6EACE68
	private void set_PartVisableMask2(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EACE70 Offset: 0x6EACE70 VA: 0x6EACE70
	public int get_PartVisableMask3() { }

	[CompilerGenerated]
	// RVA: 0x6EACE78 Offset: 0x6EACE78 VA: 0x6EACE78
	private void set_PartVisableMask3(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EACE80 Offset: 0x6EACE80 VA: 0x6EACE80
	public int get_PartVisableMask4() { }

	[CompilerGenerated]
	// RVA: 0x6EACE88 Offset: 0x6EACE88 VA: 0x6EACE88
	private void set_PartVisableMask4(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EACE90 Offset: 0x6EACE90 VA: 0x6EACE90
	public int get_FFAvatarID() { }

	[CompilerGenerated]
	// RVA: 0x6EACE98 Offset: 0x6EACE98 VA: 0x6EACE98
	private void set_FFAvatarID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EACEA0 Offset: 0x6EACEA0 VA: 0x6EACEA0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EACEA8 Offset: 0x6EACEA8 VA: 0x6EACEA8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EACEB0 Offset: 0x6EACEB0 VA: 0x6EACEB0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAD0E0 Offset: 0x6EAD0E0 VA: 0x6EAD0E0
	public void OnDestroy() { }

	// RVA: 0x6EAD228 Offset: 0x6EAD228 VA: 0x6EAD228
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
