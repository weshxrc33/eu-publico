// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayerAvatarInfoRepItem // TypeDefIndex: 14079
{

	// Fields
	public const int PROP_ID_OWNER = -269000;
	public const int PROP_ID_CUSTOMCLOTHSETID = -269001;
	public const int PROP_ID_CUSTOMCLOTHHAIRID = -269002;
	public const int PROP_ID_CUSTOMCLOTHHEADADDITIVEID = -269003;
	public const int PROP_ID_CUSTOMCLOTHFACEID = -269004;
	public const int PROP_ID_CUSTOMCLOTHCHESTID = -269005;
	public const int PROP_ID_CUSTOMCLOTHLEGSID = -269006;
	public const int PROP_ID_CUSTOMCLOTHFEETID = -269007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnOwnerChangeEvent; // 0x18
	public Action<int> OnCustomClothSetIDChangeEvent; // 0x20
	public Action<int> OnCustomClothHairIDChangeEvent; // 0x28
	public Action<int> OnCustomClothHeadAdditiveIDChangeEvent; // 0x30
	public Action<int> OnCustomClothFaceIDChangeEvent; // 0x38
	public Action<int> OnCustomClothChestIDChangeEvent; // 0x40
	public Action<int> OnCustomClothLegsIDChangeEvent; // 0x48
	public Action<int> OnCustomClothFeetIDChangeEvent; // 0x50
	[CompilerGenerated]
	private string <Owner>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <CustomClothSetID>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <CustomClothHairID>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <CustomClothHeadAdditiveID>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <CustomClothFaceID>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <CustomClothChestID>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <CustomClothLegsID>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <CustomClothFeetID>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x80

	// Properties
	public string Owner { get; set; }
	public int CustomClothSetID { get; set; }
	public int CustomClothHairID { get; set; }
	public int CustomClothHeadAdditiveID { get; set; }
	public int CustomClothFaceID { get; set; }
	public int CustomClothChestID { get; set; }
	public int CustomClothLegsID { get; set; }
	public int CustomClothFeetID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777D36C Offset: 0x777D36C VA: 0x777D36C
	public string get_Owner() { }

	[CompilerGenerated]
	// RVA: 0x777D374 Offset: 0x777D374 VA: 0x777D374
	private void set_Owner(string value) { }

	[CompilerGenerated]
	// RVA: 0x777D37C Offset: 0x777D37C VA: 0x777D37C
	public int get_CustomClothSetID() { }

	[CompilerGenerated]
	// RVA: 0x777D384 Offset: 0x777D384 VA: 0x777D384
	private void set_CustomClothSetID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777D38C Offset: 0x777D38C VA: 0x777D38C
	public int get_CustomClothHairID() { }

	[CompilerGenerated]
	// RVA: 0x777D394 Offset: 0x777D394 VA: 0x777D394
	private void set_CustomClothHairID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777D39C Offset: 0x777D39C VA: 0x777D39C
	public int get_CustomClothHeadAdditiveID() { }

	[CompilerGenerated]
	// RVA: 0x777D3A4 Offset: 0x777D3A4 VA: 0x777D3A4
	private void set_CustomClothHeadAdditiveID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777D3AC Offset: 0x777D3AC VA: 0x777D3AC
	public int get_CustomClothFaceID() { }

	[CompilerGenerated]
	// RVA: 0x777D3B4 Offset: 0x777D3B4 VA: 0x777D3B4
	private void set_CustomClothFaceID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777D3BC Offset: 0x777D3BC VA: 0x777D3BC
	public int get_CustomClothChestID() { }

	[CompilerGenerated]
	// RVA: 0x777D3C4 Offset: 0x777D3C4 VA: 0x777D3C4
	private void set_CustomClothChestID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777D3CC Offset: 0x777D3CC VA: 0x777D3CC
	public int get_CustomClothLegsID() { }

	[CompilerGenerated]
	// RVA: 0x777D3D4 Offset: 0x777D3D4 VA: 0x777D3D4
	private void set_CustomClothLegsID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777D3DC Offset: 0x777D3DC VA: 0x777D3DC
	public int get_CustomClothFeetID() { }

	[CompilerGenerated]
	// RVA: 0x777D3E4 Offset: 0x777D3E4 VA: 0x777D3E4
	private void set_CustomClothFeetID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777D3EC Offset: 0x777D3EC VA: 0x777D3EC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777D3F4 Offset: 0x777D3F4 VA: 0x777D3F4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777D3FC Offset: 0x777D3FC VA: 0x777D3FC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777D674 Offset: 0x777D674 VA: 0x777D674
	public void OnDestroy() { }

	// RVA: 0x777D7DC Offset: 0x777D7DC VA: 0x777D7DC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
