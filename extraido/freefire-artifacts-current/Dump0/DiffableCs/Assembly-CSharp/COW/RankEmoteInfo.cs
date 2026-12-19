// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RankEmoteInfo // TypeDefIndex: 25842
{

	// Fields
	public int BRHighestRank; // 0x10
	public uint BRRankSeason; // 0x14
	public uint BRRankMasterLevel; // 0x18
	public int BRRankScore; // 0x1C
	public int BRPeakRankPos; // 0x20
	public int CSHighestRank; // 0x24
	public uint CSRankSeason; // 0x28
	public uint CSRankMasterLevel; // 0x2C
	public int CSRankScore; // 0x30
	public int CSPeakRankPos; // 0x34

	// Methods

	// RVA: 0x47F41B4 Offset: 0x47F41B4 VA: 0x47F41B4
	public EmoteRankInfo ToNetworkInfo() { }

	// RVA: 0x47F4264 Offset: 0x47F4264 VA: 0x47F4264
	public static RankEmoteInfo FromNetworkInfo(EmoteRankInfo info) { }

	// RVA: 0x47F4320 Offset: 0x47F4320 VA: 0x47F4320
	public void .ctor() { }
}
