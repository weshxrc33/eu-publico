// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class KillCamManager : SingletonModule<KillCamManager> // TypeDefIndex: 13678
{

	// Fields
	private static readonly string DATA_PATH; // 0x0
	private Queue<KillCamData> m_KillCamDataQueue; // 0x18
	private List<byte> m_KillCamDataByteList; // 0x20
	private int m_KillCamDataByteListReadPos; // 0x28
	private bool m_DataReady; // 0x2C
	private uint m_KillCamTimeMS; // 0x30
	private bool m_IsKillCamShowing; // 0x34
	private ulong m_KillCamKillID; // 0x38
	private int m_FirstMsgTime; // 0x40
	private int m_LastMsgTime; // 0x44
	private uint m_BaseTime; // 0x48
	private uint m_DestTime; // 0x4C
	private uint m_DeathTips; // 0x50
	private bool m_IsKillData; // 0x54
	private EKillCamState m_CurState; // 0x58
	private bool m_CurMatchKillCamEnabled; // 0x5C
	private bool m_CurMatchAutoKillCamEnabled; // 0x5D
	private float m_CurMatchAutoKillCamDelayTime; // 0x60
	private bool m_HasReqStartKillCam; // 0x64
	private bool m_HasReqEndKillCam; // 0x65
	private uint m_EnterKillCamCount; // 0x68
	private bool m_DebugEnableKillCamDump; // 0x6C
	private MemoryStream m_KillCamMemoryStream; // 0x70
	private FastBinaryReader m_KillCamBinaryReader; // 0x78
	private float m_LastRevivedTime; // 0x80
	private const string DEATH_REPLAY_VOICE_FALLBACK_LANG = "en";
	private Dictionary<uint, DeathReplayTips> m_DeathReplayTipsDic; // 0x88
	private Dictionary<uint, Dictionary<string, ResourceID>> m_DeathReplayTipVoiceDic; // 0x90
	private byte[] m_KillCamTmpByteArray; // 0x98
	private static float nextClearResRefTime; // 0x8
	private uint m_SelfPlayerID; // 0xA0
	private ulong m_SelfUserID; // 0xA8
	private uint m_DamagerPlayerID; // 0xB0
	private bool m_HasMatchEnd; // 0xB4
	private KillCamData m_CachedMatchEndData; // 0xB8
	private int m_LatestEnterStage; // 0xC0
	private KillCamManager.ReportData m_CachedReportData; // 0xC8
	private IEnumerator m_CurrentRunningCo; // 0xD0

	// Methods

	// RVA: 0x65E2FD8 Offset: 0x65E2FD8 VA: 0x65E2FD8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x65E335C Offset: 0x65E335C VA: 0x65E335C
	private void CacheDeathReplayTipVoice(DeathReplayTips tip) { }

	// RVA: 0x65E3728 Offset: 0x65E3728 VA: 0x65E3728
	private static string GetDeathReplayVoiceLang(string voiceName) { }

	// RVA: 0x65E39C0 Offset: 0x65E39C0 VA: 0x65E39C0
	private static string GetCurrentDeathReplayVoiceLang() { }

	// RVA: 0x65E3814 Offset: 0x65E3814 VA: 0x65E3814
	private static string NormalizeDeathReplayVoiceLang(string lang) { }

	// RVA: 0x65E3AC8 Offset: 0x65E3AC8 VA: 0x65E3AC8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x65E3BB0 Offset: 0x65E3BB0 VA: 0x65E3BB0
	public void SetState(EKillCamState state) { }

	// RVA: 0x65E3C10 Offset: 0x65E3C10 VA: 0x65E3C10
	public void ResetState() { }

	// RVA: 0x65E3C68 Offset: 0x65E3C68 VA: 0x65E3C68
	public bool IsDuringSwitchState() { }

	// RVA: 0x65E3CC8 Offset: 0x65E3CC8 VA: 0x65E3CC8
	public bool IsPlayToKillCam() { }

	// RVA: 0x65E3D28 Offset: 0x65E3D28 VA: 0x65E3D28
	public bool IsKillCamToPlay() { }

	// RVA: 0x65E3D88 Offset: 0x65E3D88 VA: 0x65E3D88
	public void OnRecKillCamData(DEGLILLECHH result, List<byte> data, bool isKillCam) { }

	// RVA: 0x65E4524 Offset: 0x65E4524 VA: 0x65E4524
	private void FillKillCamDataWithQueue() { }

	// RVA: 0x65E441C Offset: 0x65E441C VA: 0x65E441C
	private void FillKillCamDataNoQueue() { }

	// RVA: 0x65E4B34 Offset: 0x65E4B34 VA: 0x65E4B34
	private void EnqueueCamData(KillCamData data) { }

	// RVA: 0x65E54A4 Offset: 0x65E54A4 VA: 0x65E54A4
	public void StartKillCam() { }

	// RVA: 0x65E5840 Offset: 0x65E5840 VA: 0x65E5840
	public void StopKillCam() { }

	// RVA: 0x65E5C54 Offset: 0x65E5C54 VA: 0x65E5C54
	public void GetKillCamPackets(List<UDPMsgPacket> outPackets) { }

	// RVA: 0x65E614C Offset: 0x65E614C VA: 0x65E614C
	private void FillPacketsWithQueue(List<UDPMsgPacket> outPackets) { }

	// RVA: 0x65E5D5C Offset: 0x65E5D5C VA: 0x65E5D5C
	private void FillPacketsNoQueue(List<UDPMsgPacket> outPackets) { }

	// RVA: 0x65E6554 Offset: 0x65E6554 VA: 0x65E6554
	public bool IsJumping() { }

	// RVA: 0x65E65B8 Offset: 0x65E65B8 VA: 0x65E65B8
	public bool IsKillCamShowing() { }

	// RVA: 0x65E6610 Offset: 0x65E6610 VA: 0x65E6610
	public void OnStarted() { }

	// RVA: 0x65E6A38 Offset: 0x65E6A38 VA: 0x65E6A38
	public void OnEnded() { }

	// RVA: 0x65E6F90 Offset: 0x65E6F90 VA: 0x65E6F90
	public void RequestKillCam() { }

	// RVA: 0x65E70FC Offset: 0x65E70FC VA: 0x65E70FC
	public void UnLoadUnusedAssets() { }

	// RVA: 0x65E73E8 Offset: 0x65E73E8 VA: 0x65E73E8
	public void GarbageCollection() { }

	// RVA: 0x65E7650 Offset: 0x65E7650 VA: 0x65E7650
	public void SetKillCamConfig(bool enabled, bool autoKillCam, float delayTime) { }

	// RVA: 0x65E70A4 Offset: 0x65E70A4 VA: 0x65E70A4
	public bool IsKillCamEnabled() { }

	// RVA: 0x65E77E8 Offset: 0x65E77E8 VA: 0x65E77E8
	public bool IsAutoKillCamEnabled() { }

	// RVA: 0x65E7840 Offset: 0x65E7840 VA: 0x65E7840
	public float AutoKillCamDelayTime() { }

	// RVA: 0x65E7898 Offset: 0x65E7898 VA: 0x65E7898
	public void RecordKillCamInfo(HMGPJFPFGNN damagePlayerID, int weaponDataID) { }

	// RVA: 0x65E79FC Offset: 0x65E79FC VA: 0x65E79FC
	public bool IsSelf(HMGPJFPFGNN playerID) { }

	// RVA: 0x65E7B00 Offset: 0x65E7B00 VA: 0x65E7B00
	public uint GetSelfPlayerID() { }

	// RVA: 0x65E7B58 Offset: 0x65E7B58 VA: 0x65E7B58
	public ulong GetSelfUserID() { }

	// RVA: 0x65E7BB0 Offset: 0x65E7BB0 VA: 0x65E7BB0
	public uint GetDamagerPlayerID() { }

	// RVA: 0x65E7C08 Offset: 0x65E7C08 VA: 0x65E7C08
	public bool KilledByOthers() { }

	// RVA: 0x65E7C6C Offset: 0x65E7C6C VA: 0x65E7C6C
	public void SetLastRevivedTime() { }

	// RVA: 0x65E7CCC Offset: 0x65E7CCC VA: 0x65E7CCC
	public bool IsRevivedRecently() { }

	// RVA: 0x65E7D5C Offset: 0x65E7D5C VA: 0x65E7D5C
	public bool InWhiteList(uint message) { }

	// RVA: 0x65E7DD4 Offset: 0x65E7DD4 VA: 0x65E7DD4
	public UDPMsgPacket CloneData(UDPMsgPacket packet) { }

	// RVA: 0x65E7F40 Offset: 0x65E7F40 VA: 0x65E7F40
	public void SetMatchEndBeforeKillCam(bool end, UDPMsgPacket packet) { }

	// RVA: 0x65E81C4 Offset: 0x65E81C4 VA: 0x65E81C4
	public void SetMatchEndDuringKillCam(bool end, UDPMsgPacket packet) { }

	// RVA: 0x65E8444 Offset: 0x65E8444 VA: 0x65E8444
	public void ForceHandleMatchEndMsg() { }

	// RVA: 0x65E87C8 Offset: 0x65E87C8 VA: 0x65E87C8
	private void ForceHandleMatchEndMsgWithQueue() { }

	// RVA: 0x65E8510 Offset: 0x65E8510 VA: 0x65E8510
	private void ForceHandleMatchEndMsgNoQueue() { }

	// RVA: 0x65E57E8 Offset: 0x65E57E8 VA: 0x65E57E8
	public bool IsMatchEnd() { }

	// RVA: 0x65E8A40 Offset: 0x65E8A40 VA: 0x65E8A40
	public void RestoreGameAdminAtMatchEnd() { }

	// RVA: 0x65E8B6C Offset: 0x65E8B6C VA: 0x65E8B6C
	public void OnLocalShowMatchEnd() { }

	// RVA: 0x65E8C68 Offset: 0x65E8C68 VA: 0x65E8C68
	public FastBinaryReader GetKillCamBinaryReader() { }

	// RVA: 0x65E8D84 Offset: 0x65E8D84 VA: 0x65E8D84
	public MemoryStream GetKillCamMemoryStream() { }

	// RVA: 0x65E8E3C Offset: 0x65E8E3C VA: 0x65E8E3C
	public void SetLatestEnterStage(int stage) { }

	// RVA: 0x65E64FC Offset: 0x65E64FC VA: 0x65E64FC
	public int GetLatestEnterStage() { }

	// RVA: 0x65E8E9C Offset: 0x65E8E9C VA: 0x65E8E9C
	public uint GetPlayedTimes() { }

	// RVA: 0x65E8EFC Offset: 0x65E8EFC VA: 0x65E8EFC
	public void SetReportData(KillCamManager.ReportData data) { }

	// RVA: 0x65E8F64 Offset: 0x65E8F64 VA: 0x65E8F64
	public KillCamManager.ReportData GetReportData() { }

	// RVA: 0x65E8FBC Offset: 0x65E8FBC VA: 0x65E8FBC
	public void ClearReportData() { }

	// RVA: 0x65E901C Offset: 0x65E901C VA: 0x65E901C
	public bool HasPendingDeathDetail() { }

	// RVA: 0x65E9180 Offset: 0x65E9180 VA: 0x65E9180
	public void SetDeathDetail(uint deathTips) { }

	// RVA: 0x65E9094 Offset: 0x65E9094 VA: 0x65E9094
	private bool IsDeathDetailHiddenByRank() { }

	// RVA: 0x65E91E0 Offset: 0x65E91E0 VA: 0x65E91E0
	private bool HasReachedDeathDetailBRRankRequirement() { }

	// RVA: 0x65E92FC Offset: 0x65E92FC VA: 0x65E92FC
	private bool HasReachedDeathDetailCSRankRequirement() { }

	// RVA: 0x65E9420 Offset: 0x65E9420 VA: 0x65E9420
	public DeathReplayTips GetDeathDetailConfig() { }

	// RVA: 0x65E94C8 Offset: 0x65E94C8 VA: 0x65E94C8
	public void PlayDeathDetailVoice() { }

	// RVA: 0x65E95DC Offset: 0x65E95DC VA: 0x65E95DC
	private ResourceID GetDeathDetailVoiceResourceID() { }

	// RVA: 0x65E5334 Offset: 0x65E5334 VA: 0x65E5334
	private void CancelFinalShotDelayCo() { }

	[IteratorStateMachine]
	// RVA: 0x65E53FC Offset: 0x65E53FC VA: 0x65E53FC
	private IEnumerator FinalShotDelayCo() { }

	// RVA: 0x65E52D4 Offset: 0x65E52D4 VA: 0x65E52D4
	public bool IsFinalShot() { }

	// RVA: 0x65E97EC Offset: 0x65E97EC VA: 0x65E97EC
	public void EnableKillCamDump(bool enable) { }

	// RVA: 0x65E4C40 Offset: 0x65E4C40 VA: 0x65E4C40
	public void DebugSaveKillCamData() { }

	// RVA: 0x65E9960 Offset: 0x65E9960 VA: 0x65E9960
	public void DebugPlayKillCamData(string name, bool skipJump) { }

	// RVA: 0x65E984C Offset: 0x65E984C VA: 0x65E984C
	private void DebugCheckPath() { }

	// RVA: 0x65E9C80 Offset: 0x65E9C80 VA: 0x65E9C80
	public void KillCamSimReconnect() { }

	// RVA: 0x65E9E34 Offset: 0x65E9E34 VA: 0x65E9E34
	public void .ctor() { }

	// RVA: 0x65E9E8C Offset: 0x65E9E8C VA: 0x65E9E8C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReportData // TypeDefIndex: 13676
{

	// Fields
	public ulong UserID; // 0x10
	public HMGPJFPFGNN PlayerID; // 0x18
	public string NickName; // 0x30
	public int MainReasonIndex; // 0x38
	public List<int> SubReasonIndex; // 0x40

	// Methods

	// RVA: 0x65E9F18 Offset: 0x65E9F18 VA: 0x65E9F18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FinalShotDelayCo>d__105 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13677
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public KillCamManager <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x65E97C0 Offset: 0x65E97C0 VA: 0x65E97C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x65E9FA4 Offset: 0x65E9FA4 VA: 0x65E9FA4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x65E9FA8 Offset: 0x65E9FA8 VA: 0x65E9FA8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x65EA0D8 Offset: 0x65EA0D8 VA: 0x65EA0D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x65EA0E0 Offset: 0x65EA0E0 VA: 0x65EA0E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x65EA120 Offset: 0x65EA120 VA: 0x65EA120 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
