// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(fileName = "MVPHeadSign3PSettings", menuName = "ScriptableObjects/MVP Head Sign 3P Settings")]
public class MVPHeadSign3PSettings : ScriptableObject // TypeDefIndex: 16232
{

	// Fields
	public Vector2 LeftWingOffset; // 0x18
	public Vector2 RightWingOffset; // 0x20
	[Tooltip("Independent left-wing connection correction in local UI units, shared by first-round and name HUD wings.")]
	public Vector2 LeftWingConnectionOffset; // 0x28
	[Tooltip("Independent right-wing connection correction in local UI units, shared by first-round and name HUD wings.")]
	public Vector2 RightWingConnectionOffset; // 0x30
	[Tooltip("Rank2027 first-round wings: shared 1P offset in MVPContainer local UI units.")]
	public Vector3 FirstRound1PVFXOffset; // 0x38
	[Tooltip("Rank2027 first-round wings: shared 3P offset in MVPContainer local UI units.")]
	public Vector3 FirstRound3PVFXOffset; // 0x44

	// Methods

	// RVA: 0x1C9145C Offset: 0x1C9145C VA: 0x1C9145C
	public void .ctor() { }
}
