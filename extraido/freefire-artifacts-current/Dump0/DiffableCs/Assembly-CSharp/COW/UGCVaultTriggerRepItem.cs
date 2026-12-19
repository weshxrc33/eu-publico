// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCVaultTriggerRepItem // TypeDefIndex: 14159
{

	// Fields
	public const int PROP_ID_VAULTDISTANCE = -406000;
	public const int PROP_ID_VAULTHEIGHT = -406001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnVaultDistanceChangeEvent; // 0x18
	public Action<float> OnVaultHeightChangeEvent; // 0x20
	[CompilerGenerated]
	private float <VaultDistance>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <VaultHeight>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public float VaultDistance { get; set; }
	public float VaultHeight { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B0B24 Offset: 0x77B0B24 VA: 0x77B0B24
	public float get_VaultDistance() { }

	[CompilerGenerated]
	// RVA: 0x77B0B2C Offset: 0x77B0B2C VA: 0x77B0B2C
	private void set_VaultDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0B34 Offset: 0x77B0B34 VA: 0x77B0B34
	public float get_VaultHeight() { }

	[CompilerGenerated]
	// RVA: 0x77B0B3C Offset: 0x77B0B3C VA: 0x77B0B3C
	private void set_VaultHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0B44 Offset: 0x77B0B44 VA: 0x77B0B44
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B0B4C Offset: 0x77B0B4C VA: 0x77B0B4C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B0B54 Offset: 0x77B0B54 VA: 0x77B0B54
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B0CE4 Offset: 0x77B0CE4 VA: 0x77B0CE4
	public void OnDestroy() { }

	// RVA: 0x77B0DEC Offset: 0x77B0DEC VA: 0x77B0DEC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
