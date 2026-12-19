// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewConfigData : CSVBaseData // TypeDefIndex: 11488
{

	// Fields
	public Vector4 ViewPort; // 0x10
	public Vector4 BoostParams; // 0x20
	public Vector4 BoostParamsBelow; // 0x30
	public Vector3 AvatarScale; // 0x40
	public Vector3 AvatarPos; // 0x4C
	public Vector3 AvatarRoation; // 0x58
	public string StringFrontendPreviewType; // 0x68
	public int CameraDepth; // 0x70
	public int AvatarLightType; // 0x74
	public int PreviewConfigIndex; // 0x78
	public uint UintAvatarType; // 0x7C
	public int Fov; // 0x80
	public bool ShowAvatarWithLobbyClothes; // 0x84
	public bool NeedDisablePostEffect; // 0x85
	public bool Preview3dModelNeedAdjustRotate; // 0x86
	public bool HideClothWhenPreviewAvatarWithGun; // 0x87
	public bool LaunchTagDisplayServerProgress; // 0x88
	public bool NeedModifyAvatarAccordingToResulotion; // 0x89
	public bool NeedPlayFacialAnim; // 0x8A
	public bool NeedStopEffect; // 0x8B
	public bool PlayPose; // 0x8C
	public bool UseRightPreviewAdapt; // 0x8D
	public bool OnlyShowKillNotifyOnce; // 0x8E
	public bool AutoShowBoostAvatar; // 0x8F
	public bool AutoCalculateBoostAvatarParams; // 0x90
	public bool OwnedLaunchTagCheckTime; // 0x91
	public bool SkipWeaponAnim; // 0x92
	public bool IsShowShadow; // 0x93
	public bool ShowSpecialClothesBg; // 0x94
	public bool NeedSpecialIdle; // 0x95
	public bool NeedShow360WeaponModel; // 0x96
	public bool NeedDisplayWeaponProperty; // 0x97
	public bool HasDifferentTypeBg; // 0x98
	public bool NeedCameraMoveBG; // 0x99
	public bool NeedToCreateUIFrontEndPreviewCtrl; // 0x9A
	public bool NeedShow3DBG; // 0x9B
	public bool NeedDisplayVehicleSkinScore; // 0x9C
	public bool BackpackAutoWearing; // 0x9D
	public bool BackpackAdjustRotation; // 0x9E
	public bool CreateCacheAvatarNeedPlaySpecialAnim; // 0x9F
	public FrontendPreviewType FrontendPreviewType; // 0xA0

	// Properties
	public FrontEndPreviewComponent.AvatarType AvatarType { get; }

	// Methods

	// RVA: 0x488CA7C Offset: 0x488CA7C VA: 0x488CA7C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x488CAEC Offset: 0x488CAEC VA: 0x488CAEC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x488CFA0 Offset: 0x488CFA0 VA: 0x488CFA0
	public void ApplyMallPreviewConfig() { }

	// RVA: 0x488D0B8 Offset: 0x488D0B8 VA: 0x488D0B8
	public FrontEndPreviewComponent.AvatarType get_AvatarType() { }

	// RVA: 0x488D110 Offset: 0x488D110 VA: 0x488D110 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x488D258 Offset: 0x488D258 VA: 0x488D258 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x488DCCC Offset: 0x488DCCC VA: 0x488DCCC
	public Vector3 TransStringToVector3(string head, string[] headers, string[] values) { }

	// RVA: 0x488DA50 Offset: 0x488DA50 VA: 0x488DA50
	public Vector4 TransStringToVector4(string head, string[] headers, string[] values) { }

	// RVA: 0x488DEF4 Offset: 0x488DEF4 VA: 0x488DEF4
	public void .ctor() { }

	// RVA: 0x488DF7C Offset: 0x488DF7C VA: 0x488DF7C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x488DFC8 Offset: 0x488DFC8 VA: 0x488DFC8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x488DFD0 Offset: 0x488DFD0 VA: 0x488DFD0
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x488DFD8 Offset: 0x488DFD8 VA: 0x488DFD8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
