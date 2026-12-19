// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class OverlayDataAsset : ScriptableObject, ISerializationCallbackReceiver, INameProvider // TypeDefIndex: 1092
{

	// Fields
	public string overlayName; // 0x18
	public int nameHash; // 0x20
	public OverlayDataAsset.OverlayType overlayType; // 0x24
	public Rect rect; // 0x28
	public Texture alphaMask; // 0x38
	public Texture[] textureList; // 0x40
	[UMAAssetFieldVisible]
	public UMAMaterial material; // 0x48

	// Methods

	// RVA: 0x18BA46C Offset: 0x18BA46C VA: 0x18BA46C Slot: 6
	public string GetAssetName() { }

	// RVA: 0x18BA474 Offset: 0x18BA474 VA: 0x18BA474 Slot: 7
	public int GetNameHash() { }

	// RVA: 0x18BA47C Offset: 0x18BA47C VA: 0x18BA47C Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x18BA4A8 Offset: 0x18BA4A8 VA: 0x18BA4A8 Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x18BA4AC Offset: 0x18BA4AC VA: 0x18BA4AC
	public Texture GetAlphaMask() { }

	// RVA: 0x18B13A8 Offset: 0x18B13A8 VA: 0x18B13A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OverlayType // TypeDefIndex: 1091
{

	// Fields
	public int value__; // 0x0
	public const OverlayDataAsset.OverlayType Normal = 0;
	public const OverlayDataAsset.OverlayType Cutout = 1;
	public const OverlayDataAsset.OverlayType Additive = 2;
}
