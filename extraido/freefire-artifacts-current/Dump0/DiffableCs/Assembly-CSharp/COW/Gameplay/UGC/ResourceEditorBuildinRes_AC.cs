// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class ResourceEditorBuildinRes_AC : TSingleton<ResourceEditorBuildinRes_AC> // TypeDefIndex: 33424
{

	// Fields
	private Dictionary<uint, HKKEPLOBMMP> m_id2AcData; // 0x10
	private Dictionary<string, HKKEPLOBMMP> m_resuuid2AcData; // 0x18
	private List<CSVBaseData> m_cacheTableDataList; // 0x20
	private static string S_Idle; // 0x0

	// Methods

	// RVA: 0x5940048 Offset: 0x5940048 VA: 0x5940048
	private void validateACTable() { }

	// RVA: 0x5940238 Offset: 0x5940238 VA: 0x5940238
	private GANAEOOGJFH getOrAddState(HKKEPLOBMMP ac, WorkshopNPCACGenarate acData) { }

	// RVA: 0x5940458 Offset: 0x5940458 VA: 0x5940458
	private HKKEPLOBMMP buildAC(uint typeOrPetID) { }

	// RVA: 0x5940BB4 Offset: 0x5940BB4 VA: 0x5940BB4
	public float GetAnimationClipLength(string resName) { }

	// RVA: 0x5940D1C Offset: 0x5940D1C VA: 0x5940D1C
	public HKKEPLOBMMP CreateNewNPCACDataReplaceIdle(uint typeOrPetID, string idleClipUUID, float clipLength) { }

	// RVA: 0x5941010 Offset: 0x5941010 VA: 0x5941010
	public string GetOrAddSharedACDataFromManager(uint typeOrPetID, string idleClipUUID, bool forceUpdate = true) { }

	// RVA: 0x5941928 Offset: 0x5941928 VA: 0x5941928
	public void .ctor() { }

	// RVA: 0x5941980 Offset: 0x5941980 VA: 0x5941980
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 33423
{

	// Fields
	public HKKEPLOBMMP acData; // 0x10
	public byte[] data; // 0x18
	public DDBPKDMLJAE resItem; // 0x20

	// Methods

	// RVA: 0x594143C Offset: 0x594143C VA: 0x594143C
	public void .ctor() { }

	// RVA: 0x59419EC Offset: 0x59419EC VA: 0x59419EC
	internal void <GetOrAddSharedACDataFromManager>b__0(bool succ, UGCResAnimationClip resObj) { }
}
