// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCCustomEntityAttributeManager : MonoSingleton<UGCCustomEntityAttributeManager> // TypeDefIndex: 32917
{

	// Fields
	private EditorEntityData m_EditorEntityData; // 0x20
	private Dictionary<string, HKGAMAIHOJG> m_TypeEntityAttributeDic; // 0x28

	// Properties
	public EditorEntityData EditorEntityData { get; }
	public Dictionary<string, HKGAMAIHOJG> TypeEntityAttributeDic { get; }

	// Methods

	// RVA: 0x57A22D8 Offset: 0x57A22D8 VA: 0x57A22D8
	public EditorEntityData get_EditorEntityData() { }

	// RVA: 0x57A23B0 Offset: 0x57A23B0 VA: 0x57A23B0
	public Dictionary<string, HKGAMAIHOJG> get_TypeEntityAttributeDic() { }

	// RVA: 0x57A2410 Offset: 0x57A2410 VA: 0x57A2410 Slot: 5
	public override void Init() { }

	// RVA: 0x57A24F4 Offset: 0x57A24F4 VA: 0x57A24F4
	public void AfterLoadProject() { }

	// RVA: 0x57A280C Offset: 0x57A280C VA: 0x57A280C
	public void Clean() { }

	// RVA: 0x57A289C Offset: 0x57A289C VA: 0x57A289C
	public byte[] ToBytes() { }

	// RVA: 0x57A2944 Offset: 0x57A2944 VA: 0x57A2944
	public bool FromBytes(byte[] dataBytes, OJPNCONCAAP version) { }

	// RVA: 0x57A2A60 Offset: 0x57A2A60 VA: 0x57A2A60
	private void Adapter() { }

	// RVA: 0x57A2E80 Offset: 0x57A2E80 VA: 0x57A2E80
	public List<OGFHBHBBANE> ExportReplicationData() { }

	// RVA: 0x57A317C Offset: 0x57A317C VA: 0x57A317C
	public void ClearCustomRepData(OJHNAENLBIO data) { }

	// RVA: 0x57A32D8 Offset: 0x57A32D8 VA: 0x57A32D8
	public void SetTypeEntity(string type, HKGAMAIHOJG data) { }

	// RVA: 0x57A26DC Offset: 0x57A26DC VA: 0x57A26DC
	public bool AddTypeEntity(string type) { }

	// RVA: 0x57A3634 Offset: 0x57A3634 VA: 0x57A3634
	public bool CheckNameExist(string name, HKGAMAIHOJG customData, NEFHMBFIPBK excludeData) { }

	// RVA: 0x57A2634 Offset: 0x57A2634 VA: 0x57A2634
	public bool HasTypeEntity(string type) { }

	// RVA: 0x57A37F0 Offset: 0x57A37F0 VA: 0x57A37F0
	public string GetAttributeName(string type, int index) { }

	// RVA: 0x57A3930 Offset: 0x57A3930 VA: 0x57A3930
	public string GetAttributeNameByPropID(string type, long propID) { }

	// RVA: 0x57A3ACC Offset: 0x57A3ACC VA: 0x57A3ACC
	private List<NEFHMBFIPBK> CopyReplicationDataItem(List<NEFHMBFIPBK> data) { }

	// RVA: 0x57A3E24 Offset: 0x57A3E24 VA: 0x57A3E24
	public HKGAMAIHOJG GetCustomReplicatioEntityData(string type) { }

	// RVA: 0x57A3F04 Offset: 0x57A3F04 VA: 0x57A3F04
	public HKGAMAIHOJG GetNewCustomReplicatioEntityData(string type) { }

	// RVA: 0x57A4098 Offset: 0x57A4098 VA: 0x57A4098
	public HKGAMAIHOJG GetNewCustomReplicatioEntityDataWithDefault(string type) { }

	// RVA: 0x57A4224 Offset: 0x57A4224 VA: 0x57A4224
	public long GenerateNewCustomVarPropId(HKGAMAIHOJG typeEntity) { }

	// RVA: 0x57A4420 Offset: 0x57A4420 VA: 0x57A4420
	private List<ODCPFJOCICM> CopyReplicationDataToInstance(HKGAMAIHOJG typeEntity) { }

	// RVA: 0x57A4690 Offset: 0x57A4690 VA: 0x57A4690
	public bool CreateInstanceEntity(string entityType, string entityID) { }

	// RVA: 0x57A49D4 Offset: 0x57A49D4 VA: 0x57A49D4
	public List<ODCPFJOCICM> GetInstanceEntityCustomAttributes(string id) { }

	// RVA: 0x57A4A64 Offset: 0x57A4A64 VA: 0x57A4A64
	public List<ODCPFJOCICM> GetInstanceEntityCustomAttributesByEntityType(string id, string entityType) { }

	// RVA: 0x57A4B28 Offset: 0x57A4B28 VA: 0x57A4B28
	public bool HasEntity(string id) { }

	// RVA: 0x57A35D0 Offset: 0x57A35D0 VA: 0x57A35D0
	private UGCVarValueDataV2 GetNewVarValueData(UGCVarValueDataV2 oriData) { }

	// RVA: 0x57A4BC4 Offset: 0x57A4BC4 VA: 0x57A4BC4
	private UGCVarValueDataV2 CloneUGCVarValueDataV2(UGCVarValueDataV2 oriData) { }

	// RVA: 0x57A50E0 Offset: 0x57A50E0 VA: 0x57A50E0
	public void RedefineInstanceEntityAttribute(HKGAMAIHOJG typeEntity) { }

	// RVA: 0x57A5264 Offset: 0x57A5264 VA: 0x57A5264
	private void ModifyCustomRepData(OJHNAENLBIO data, HKGAMAIHOJG typeEntity) { }

	// RVA: 0x57A5AC4 Offset: 0x57A5AC4 VA: 0x57A5AC4
	private bool IsBelongToEntityType(long propID, string entityType) { }

	// RVA: 0x57A5BBC Offset: 0x57A5BBC VA: 0x57A5BBC
	public void .ctor() { }

	// RVA: 0x57A5C14 Offset: 0x57A5C14 VA: 0x57A5C14
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32912
{

	// Fields
	public static readonly UGCCustomEntityAttributeManager.<>c <>9; // 0x0
	public static Predicate<ODCPFJOCICM> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x57A5C18 Offset: 0x57A5C18 VA: 0x57A5C18
	private static void .cctor() { }

	// RVA: 0x57A5C7C Offset: 0x57A5C7C VA: 0x57A5C7C
	public void .ctor() { }

	// RVA: 0x57A5C84 Offset: 0x57A5C84 VA: 0x57A5C84
	internal bool <ClearCustomRepData>b__13_0(ODCPFJOCICM e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 32913
{

	// Fields
	public long propID; // 0x10

	// Methods

	// RVA: 0x57A3AC4 Offset: 0x57A3AC4 VA: 0x57A3AC4
	public void .ctor() { }

	// RVA: 0x57A5CA4 Offset: 0x57A5CA4 VA: 0x57A5CA4
	internal bool <GetAttributeNameByPropID>b__0(NEFHMBFIPBK e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 32914
{

	// Fields
	public OJHNAENLBIO data; // 0x10
	public HKGAMAIHOJG typeEntity; // 0x18

	// Methods

	// RVA: 0x57A5AB4 Offset: 0x57A5AB4 VA: 0x57A5AB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_1 // TypeDefIndex: 32915
{

	// Fields
	public int i; // 0x10
	public UGCCustomEntityAttributeManager.<>c__DisplayClass33_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x57A5ABC Offset: 0x57A5ABC VA: 0x57A5ABC
	public void .ctor() { }

	// RVA: 0x57A5CC8 Offset: 0x57A5CC8 VA: 0x57A5CC8
	internal bool <ModifyCustomRepData>b__0(NEFHMBFIPBK e) { }

	// RVA: 0x57A5D58 Offset: 0x57A5D58 VA: 0x57A5D58
	internal bool <ModifyCustomRepData>b__1(NEFHMBFIPBK e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_2 // TypeDefIndex: 32916
{

	// Fields
	public int i; // 0x10
	public UGCCustomEntityAttributeManager.<>c__DisplayClass33_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x57A5BB4 Offset: 0x57A5BB4 VA: 0x57A5BB4
	public void .ctor() { }

	// RVA: 0x57A5DE8 Offset: 0x57A5DE8 VA: 0x57A5DE8
	internal bool <ModifyCustomRepData>b__2(ODCPFJOCICM repData) { }
}
