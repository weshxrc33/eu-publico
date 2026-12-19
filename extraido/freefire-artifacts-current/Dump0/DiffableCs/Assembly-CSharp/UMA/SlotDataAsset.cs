// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class SlotDataAsset : ScriptableObject, ISerializationCallbackReceiver, INameProvider // TypeDefIndex: 1108
{

	// Fields
	public string slotName; // 0x18
	public int nameHash; // 0x20
	[UMAAssetFieldVisible]
	public UMAMaterial material; // 0x28
	public float overlayScale; // 0x30
	public string[] animatedBoneNames; // 0x38
	[HideInInspector]
	public int[] animatedBoneHashes; // 0x40
	public UMAMeshAsset meshAsset; // 0x48
	public int subMeshIndex; // 0x50
	public string slotGroup; // 0x58
	public string[] dynamicBoneRoots; // 0x60
	public UMADynamicBoneProperties[] dynamicBones; // 0x68
	public UMADynamicBoneAngleLimitProperties[] dynamicBoneAngleLimits; // 0x70
	public UMADynamicBoneColliderProperties[] dynamicBoneColliders; // 0x78
	public List<HangStringProperty> fluxAssets; // 0x80
	public OverlayDataAsset overlayAsset; // 0x88

	// Methods

	// RVA: 0x19A3578 Offset: 0x19A3578 VA: 0x19A3578 Slot: 6
	public string GetAssetName() { }

	// RVA: 0x19A3580 Offset: 0x19A3580 VA: 0x19A3580 Slot: 7
	public int GetNameHash() { }

	// RVA: 0x19A3588 Offset: 0x19A3588 VA: 0x19A3588 Slot: 8
	public virtual AdditiveInfo GetAdditiveInfo() { }

	// RVA: 0x19A3590 Offset: 0x19A3590 VA: 0x19A3590
	public bool ValidateDynamicBones() { }

	// RVA: 0x19A2FEC Offset: 0x19A2FEC VA: 0x19A2FEC
	public UMAMeshData GetMeshData() { }

	// RVA: 0x19A3698 Offset: 0x19A3698 VA: 0x19A3698
	public int GetTextureChannelCount(UMAGeneratorBase generator) { }

	// RVA: 0x19A36C0 Offset: 0x19A36C0 VA: 0x19A36C0 Slot: 3
	public override string ToString() { }

	// RVA: 0x19A3718 Offset: 0x19A3718 VA: 0x19A3718
	public void UpdateMeshAsset(UMAMeshAsset mas) { }

	// RVA: 0x19A3720 Offset: 0x19A3720 VA: 0x19A3720 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x19A374C Offset: 0x19A374C VA: 0x19A374C Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x19A3750 Offset: 0x19A3750 VA: 0x19A3750
	public void .ctor() { }
}
