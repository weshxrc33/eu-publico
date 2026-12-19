// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CooperateEmoteData : CSVBaseData, IGetId // TypeDefIndex: 11379
{

	// Fields
	public Vector3 MaleRootPosition; // 0x10
	public Vector3 FemaleRootPosition; // 0x1C
	public ResourceID[] RandomMaleVFXS; // 0x28
	public ResourceID[] RandomFemaleVFXS; // 0x30
	public ResourceID PreviewMaleCooperateEmoteResID; // 0x38
	public uint SetID; // 0x3C
	public ResourceID PreviewFemaleVFX; // 0x40
	public ResourceID PreviewMaleVFX; // 0x44
	public ResourceID PreviewFemaleCooperateEmoteIdleResID; // 0x48
	public ResourceID PreviewFemaleCooperateEmoteResID; // 0x4C
	public float LobbyPositionParams; // 0x50
	public ResourceID PreviewMaleCooperateEmoteIdleID; // 0x54
	public uint ItemID; // 0x58

	// Methods

	// RVA: 0x4750EAC Offset: 0x4750EAC VA: 0x4750EAC
	public bool NeedRandSeed() { }

	// RVA: 0x4750F48 Offset: 0x4750F48 VA: 0x4750F48
	public ResourceID GetRandomPreviewVFX(bool isFemale, uint seed = 0) { }

	// RVA: 0x47510E8 Offset: 0x47510E8 VA: 0x47510E8 Slot: 14
	public uint GetId() { }

	// RVA: 0x4751140 Offset: 0x4751140 VA: 0x4751140 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4751198 Offset: 0x4751198 VA: 0x4751198 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x47511F0 Offset: 0x47511F0 VA: 0x47511F0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x475145C Offset: 0x475145C VA: 0x475145C
	public void .ctor() { }

	// RVA: 0x47514E4 Offset: 0x47514E4 VA: 0x47514E4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x47514EC Offset: 0x47514EC VA: 0x47514EC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x47514F4 Offset: 0x47514F4 VA: 0x47514F4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
