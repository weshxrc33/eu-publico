// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(fileName = "FrontEndPreviewConfig", menuName = "FrontEndPreviewConfig creator")]
[Serializable]
public class FrontEndPreviewConfig : ScriptableObject // TypeDefIndex: 11487
{

	// Fields
	public List<FrontEndPreviewConfig.PreviewOneConifg> previewlist; // 0x18

	// Methods

	// RVA: 0x488C348 Offset: 0x488C348 VA: 0x488C348
	public void Init() { }

	// RVA: 0x488C884 Offset: 0x488C884 VA: 0x488C884
	public FrontEndPreviewConfig.PreviewOneConifg GetPreviewItemByIndex(int index) { }

	// RVA: 0x488C924 Offset: 0x488C924 VA: 0x488C924
	public FrontEndPreviewConfig.PreviewOneItem GetConfig(int index, FrontEndPreviewComponent.CollectionPreviewType collectionPreviewType) { }

	// RVA: 0x488CA5C Offset: 0x488CA5C VA: 0x488CA5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PreviewOneConifg // TypeDefIndex: 11485
{

	// Fields
	public FrontEndPreviewConfig.PreviewOneItem BagPack; // 0x10
	public FrontEndPreviewConfig.PreviewOneItem LootBox; // 0x18
	public FrontEndPreviewConfig.PreviewOneItem Parachute; // 0x20
	public FrontEndPreviewConfig.PreviewOneItem SkyBoard; // 0x28
	public FrontEndPreviewConfig.PreviewOneItem Weapon; // 0x30
	public FrontEndPreviewConfig.PreviewOneItem MeleeWeapon; // 0x38
	public FrontEndPreviewConfig.PreviewOneItem GrenadeWeapon; // 0x40
	public FrontEndPreviewConfig.PreviewOneItem VehicleSkin; // 0x48
	public FrontEndPreviewConfig.PreviewOneItem Camera; // 0x50
	public FrontEndPreviewConfig.PreviewOneItem RedEnvelope; // 0x58
	public FrontEndPreviewConfig.PreviewOneItem Pet; // 0x60
	public FrontEndPreviewConfig.PreviewOneItem Flight; // 0x68
	public FrontEndPreviewConfig.PreviewOneItem HyperBook; // 0x70
	public FrontEndPreviewConfig.PreviewOneItem IceWall; // 0x78
	public FrontEndPreviewConfig.PreviewOneItem SmokeGrenade; // 0x80
	public FrontEndPreviewConfig.PreviewOneItem FlyingKnife; // 0x88
	public FrontEndPreviewConfig.PreviewOneItem Emote; // 0x90
	public FrontEndPreviewConfig.PreviewOneItem HorseVehicle; // 0x98
	public FrontEndPreviewConfig.PreviewOneItem PanWeapon; // 0xA0
	[HideInInspector]
	public Dictionary<int, FrontEndPreviewConfig.PreviewOneItem> PreviewOneItems; // 0xA8
	public Vector4 MiddlePoint; // 0xB0

	// Methods

	// RVA: 0x488CA64 Offset: 0x488CA64 VA: 0x488CA64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PreviewOneItem // TypeDefIndex: 11486
{

	// Fields
	public FrontEndPreviewCameraType CameraType; // 0x10
	public FrontEndPreviewComponent.CollectionPreviewType CollectionPreviewType; // 0x14
	public Vector3 transfrom; // 0x18
	public Vector3 rotation; // 0x24
	public Vector3 scale; // 0x30
	public int CameraFov; // 0x3C
	public bool NeedZoomIn; // 0x40
	public bool SpecialViewPort; // 0x41

	// Methods

	// RVA: 0x488CA6C Offset: 0x488CA6C VA: 0x488CA6C
	public void .ctor() { }
}
