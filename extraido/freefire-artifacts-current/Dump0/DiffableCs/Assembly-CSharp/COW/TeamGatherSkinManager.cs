// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TeamGatherSkinManager : SingletonModule<TeamGatherSkinManager> // TypeDefIndex: 11932
{

	// Fields
	public const uint DefaultSkinID = 1;
	private readonly Dictionary<uint, TeamGatherSkinData> m_SkinDatas; // 0x18
	private TeamGatherSkinData m_FallbackSkinData; // 0x20

	// Methods

	// RVA: 0x50D163C Offset: 0x50D163C VA: 0x50D163C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50D1F20 Offset: 0x50D1F20 VA: 0x50D1F20 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50D1FB8 Offset: 0x50D1FB8 VA: 0x50D1FB8
	public TeamGatherSkinData GetSkinData(uint skinID) { }

	// RVA: 0x50D1D20 Offset: 0x50D1D20 VA: 0x50D1D20
	private static TeamGatherSkinData CreateFallbackSkinData() { }

	// RVA: 0x50D1900 Offset: 0x50D1900 VA: 0x50D1900
	private static void FillEmptyResources(TeamGatherSkinData skinData) { }

	// RVA: 0x50D219C Offset: 0x50D219C VA: 0x50D219C
	public void .ctor() { }
}
