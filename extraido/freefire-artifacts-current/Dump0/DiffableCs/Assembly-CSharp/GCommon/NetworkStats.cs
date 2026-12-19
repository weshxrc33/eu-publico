// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class NetworkStats : SingletonModule<NetworkStats> // TypeDefIndex: 38889
{

	// Fields
	[CompilerGenerated]
	private ulong <TotalPacketSent>k__BackingField; // 0x18
	[CompilerGenerated]
	private ulong <TotalRUDPPacketSent>k__BackingField; // 0x20
	[CompilerGenerated]
	private ulong <TotalRUDPPacketResent>k__BackingField; // 0x28
	[CompilerGenerated]
	private ulong <TotalPRIReceived>k__BackingField; // 0x30
	[CompilerGenerated]
	private ulong <TotalPRIHandled>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <PlayerStateSyncStallCount>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <PlayerStateSyncStallTotalSec>k__BackingField; // 0x44
	private float m_LastPlayerStateSyncTime; // 0x48
	private long m_StallPingSum; // 0x50
	private const int MAX_TRACKED_CMDS = 128;
	private readonly Dictionary<uint, uint> m_ResentByCmd; // 0x58
	private static readonly Comparison<KeyValuePair<uint, uint>> s_ResentDescComparer; // 0x0

	// Properties
	public ulong TotalPacketSent { get; set; }
	public ulong TotalRUDPPacketSent { get; set; }
	public ulong TotalRUDPPacketResent { get; set; }
	public ulong TotalPRIReceived { get; set; }
	public ulong TotalPRIHandled { get; set; }
	public uint PlayerStateSyncStallCount { get; set; }
	public float PlayerStateSyncStallTotalSec { get; set; }
	public int PlayerStateSyncStallAvgPing { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7188E70 Offset: 0x7188E70 VA: 0x7188E70
	public ulong get_TotalPacketSent() { }

	[CompilerGenerated]
	// RVA: 0x7188E78 Offset: 0x7188E78 VA: 0x7188E78
	private void set_TotalPacketSent(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x7188E80 Offset: 0x7188E80 VA: 0x7188E80
	public ulong get_TotalRUDPPacketSent() { }

	[CompilerGenerated]
	// RVA: 0x7188E88 Offset: 0x7188E88 VA: 0x7188E88
	private void set_TotalRUDPPacketSent(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x7188E90 Offset: 0x7188E90 VA: 0x7188E90
	public ulong get_TotalRUDPPacketResent() { }

	[CompilerGenerated]
	// RVA: 0x7188E98 Offset: 0x7188E98 VA: 0x7188E98
	private void set_TotalRUDPPacketResent(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x7188EA0 Offset: 0x7188EA0 VA: 0x7188EA0
	public ulong get_TotalPRIReceived() { }

	[CompilerGenerated]
	// RVA: 0x7188EA8 Offset: 0x7188EA8 VA: 0x7188EA8
	private void set_TotalPRIReceived(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x7188EB0 Offset: 0x7188EB0 VA: 0x7188EB0
	public ulong get_TotalPRIHandled() { }

	[CompilerGenerated]
	// RVA: 0x7188EB8 Offset: 0x7188EB8 VA: 0x7188EB8
	private void set_TotalPRIHandled(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x7188EC0 Offset: 0x7188EC0 VA: 0x7188EC0
	public uint get_PlayerStateSyncStallCount() { }

	[CompilerGenerated]
	// RVA: 0x7188EC8 Offset: 0x7188EC8 VA: 0x7188EC8
	private void set_PlayerStateSyncStallCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x7188ED0 Offset: 0x7188ED0 VA: 0x7188ED0
	public float get_PlayerStateSyncStallTotalSec() { }

	[CompilerGenerated]
	// RVA: 0x7188ED8 Offset: 0x7188ED8 VA: 0x7188ED8
	private void set_PlayerStateSyncStallTotalSec(float value) { }

	// RVA: 0x7188EE0 Offset: 0x7188EE0 VA: 0x7188EE0
	public int get_PlayerStateSyncStallAvgPing() { }

	// RVA: 0x7188EFC Offset: 0x7188EFC VA: 0x7188EFC
	public void PacketSent(bool isReliable) { }

	// RVA: 0x7188F1C Offset: 0x7188F1C VA: 0x7188F1C
	public void PacketResent() { }

	// RVA: 0x7188F40 Offset: 0x7188F40 VA: 0x7188F40
	public void PacketResent(uint cmd) { }

	// RVA: 0x7189058 Offset: 0x7189058 VA: 0x7189058
	public void TryPlayerStateSyncBeacon(float now, int curPing, float thresholdSec) { }

	// RVA: 0x718909C Offset: 0x718909C VA: 0x718909C
	public uint ResentCountOfCmd(uint cmd) { }

	// RVA: 0x7189120 Offset: 0x7189120 VA: 0x7189120
	public void GetTopResentCmds(int topN, List<KeyValuePair<uint, uint>> outList) { }

	// RVA: 0x7189394 Offset: 0x7189394 VA: 0x7189394
	public void PRIReceived() { }

	// RVA: 0x71893A4 Offset: 0x71893A4 VA: 0x71893A4
	public void PRIHandled() { }

	// RVA: 0x71893B4 Offset: 0x71893B4 VA: 0x71893B4
	public void Clear() { }

	// RVA: 0x7189428 Offset: 0x7189428 VA: 0x7189428 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x718942C Offset: 0x718942C VA: 0x718942C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x71894A0 Offset: 0x71894A0 VA: 0x71894A0
	public void .ctor() { }

	// RVA: 0x718954C Offset: 0x718954C VA: 0x718954C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38888
{

	// Fields
	public static readonly NetworkStats.<>c <>9; // 0x0

	// Methods

	// RVA: 0x7189618 Offset: 0x7189618 VA: 0x7189618
	private static void .cctor() { }

	// RVA: 0x718967C Offset: 0x718967C VA: 0x718967C
	public void .ctor() { }

	// RVA: 0x7189684 Offset: 0x7189684 VA: 0x7189684
	internal int <.cctor>b__47_0(KeyValuePair<uint, uint> a, KeyValuePair<uint, uint> b) { }
}
