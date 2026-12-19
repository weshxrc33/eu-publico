// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCIceWallRepItem // TypeDefIndex: 14019
{

	// Fields
	public const int PROP_ID_MAXHP = -235000;
	public const int PROP_ID_LIFETIME = -235001;
	public const int PROP_ID_MAXCOUNT = -235002;
	public const int PROP_ID_ASSETCONFIGID = -235003;
	public const int PROP_ID_OVERLOADBYPLAYERWEAPONSKIN = -235004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnAssetConfigIDChangeEvent; // 0x18
	public Action<bool> OnOverloadByPlayerWeaponSkinChangeEvent; // 0x20
	[CompilerGenerated]
	private int <AssetConfigID>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <OverloadByPlayerWeaponSkin>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public int AssetConfigID { get; set; }
	public bool OverloadByPlayerWeaponSkin { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724DA08 Offset: 0x724DA08 VA: 0x724DA08
	public int get_AssetConfigID() { }

	[CompilerGenerated]
	// RVA: 0x724DA10 Offset: 0x724DA10 VA: 0x724DA10
	private void set_AssetConfigID(int value) { }

	[CompilerGenerated]
	// RVA: 0x724DA18 Offset: 0x724DA18 VA: 0x724DA18
	public bool get_OverloadByPlayerWeaponSkin() { }

	[CompilerGenerated]
	// RVA: 0x724DA20 Offset: 0x724DA20 VA: 0x724DA20
	private void set_OverloadByPlayerWeaponSkin(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724DA28 Offset: 0x724DA28 VA: 0x724DA28
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724DA30 Offset: 0x724DA30 VA: 0x724DA30
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724DA38 Offset: 0x724DA38 VA: 0x724DA38
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724DBC8 Offset: 0x724DBC8 VA: 0x724DBC8
	public void OnDestroy() { }

	// RVA: 0x724DCD0 Offset: 0x724DCD0 VA: 0x724DCD0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
