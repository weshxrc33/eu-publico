// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PlayDoubleAvatarAnimParams // TypeDefIndex: 24137
{

	// Fields
	public PlayDoubleAvatarAnimParams.AvatarAnimParams avatarAnimParmsA; // 0x10
	public PlayDoubleAvatarAnimParams.AvatarAnimParams avatarAnimParmsB; // 0x18
	public Vector3 cameraRotation; // 0x20
	public bool inputDisable; // 0x2C

	// Methods

	// RVA: 0x42AE578 Offset: 0x42AE578 VA: 0x42AE578
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarAnimParams // TypeDefIndex: 24136
{

	// Fields
	public List<uint> clothIDList; // 0x10
	public int animID; // 0x18
	public string specialAnim; // 0x20
	public string idleAnim; // 0x28
	public AvatarTransformInfo avatarInfo; // 0x30
	public HashSet<uint> unlockClothEffectItemIDList; // 0x38

	// Methods

	// RVA: 0x42AE6B0 Offset: 0x42AE6B0 VA: 0x42AE6B0
	public void .ctor() { }
}
