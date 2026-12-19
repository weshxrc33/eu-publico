// Dll : Assembly-CSharp.dll
// Namespace: 
public class JSGhostModel : MonoBehaviour // TypeDefIndex: 84
{

	// Fields
	public SkinnedMeshRenderer mainRenderer; // 0x20
	public ParticleSystem glowVFX; // 0x28
	private static readonly Color[] s_TeamColorGhostVFX; // 0x0

	// Methods

	// RVA: 0x1548CA0 Offset: 0x1548CA0 VA: 0x1548CA0
	public static ResourceID ResolveGhostModelResID() { }

	// RVA: 0x1548D24 Offset: 0x1548D24 VA: 0x1548D24
	public void ApplyPresentation(HMGPJFPFGNN ownerID, BBGDNKOJHBG kind, bool following) { }

	// RVA: 0x154907C Offset: 0x154907C VA: 0x154907C
	public bool ApplyGhostVFX(HMGPJFPFGNN ownerID) { }

	// RVA: 0x1548D9C Offset: 0x1548D9C VA: 0x1548D9C
	public bool ApplyGhostMaterial(HMGPJFPFGNN ownerID) { }

	// RVA: 0x15492B8 Offset: 0x15492B8 VA: 0x15492B8
	public void ApplyGhostScale(BBGDNKOJHBG kind, bool following) { }

	// RVA: 0x1549698 Offset: 0x1549698 VA: 0x1549698
	private static ResourceID ResolveGhostMaterialResID(HMGPJFPFGNN ownerID) { }

	// RVA: 0x15493E0 Offset: 0x15493E0 VA: 0x15493E0
	private static bool TryResolveFriendlyTeamIndex(HMGPJFPFGNN ownerID, out int teamIndex) { }

	// RVA: 0x15497CC Offset: 0x15497CC VA: 0x15497CC
	public void .ctor() { }

	// RVA: 0x15497D4 Offset: 0x15497D4 VA: 0x15497D4
	private static void .cctor() { }
}
