// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class UMAMeshAsset : ScriptableObject, ISerializationCallbackReceiver, INameProvider // TypeDefIndex: 1148
{

	// Fields
	public string meshName; // 0x18
	public int nameHash; // 0x20
	public string[] animatedBoneNames; // 0x28
	[HideInInspector]
	public int[] animatedBoneHashes; // 0x30
	public UMAMeshData meshData; // 0x38
	public string slotGroup; // 0x40

	// Methods

	// RVA: 0x1AC4CA0 Offset: 0x1AC4CA0 VA: 0x1AC4CA0 Slot: 6
	public string GetAssetName() { }

	// RVA: 0x1AC4CA8 Offset: 0x1AC4CA8 VA: 0x1AC4CA8 Slot: 7
	public int GetNameHash() { }

	// RVA: 0x1AC4CB0 Offset: 0x1AC4CB0 VA: 0x1AC4CB0
	public void Release() { }

	// RVA: 0x1AC4CBC Offset: 0x1AC4CBC VA: 0x1AC4CBC
	public void .ctor() { }

	// RVA: 0x1AC4D5C Offset: 0x1AC4D5C VA: 0x1AC4D5C Slot: 3
	public override string ToString() { }

	// RVA: 0x1AC4DB4 Offset: 0x1AC4DB4 VA: 0x1AC4DB4
	public static bool GetMaleInfoByName(string assetName, ref bool isMale) { }

	// RVA: 0x1AC4F08 Offset: 0x1AC4F08 VA: 0x1AC4F08 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x1AC4F34 Offset: 0x1AC4F34 VA: 0x1AC4F34 Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x1AC4F38 Offset: 0x1AC4F38 VA: 0x1AC4F38
	public void Assign(UMAMeshAsset source) { }
}
