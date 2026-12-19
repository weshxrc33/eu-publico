// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskLadderMatchSplash : AutoPopupTask // TypeDefIndex: 14569
{

	// Fields
	private const float CdnPreloadTimeoutSeconds = 3;
	private UILadderMatchSplashController m_SplashCtrl; // 0x10
	private string m_CdnBgUrl; // 0x18
	private bool m_WaitingForCdn; // 0x20
	private bool m_CdnPreloadReady; // 0x21
	private float m_CdnPreloadStartTime; // 0x24

	// Properties
	private static string SplashShownKey { get; }

	// Methods

	// RVA: 0x1658BE8 Offset: 0x1658BE8 VA: 0x1658BE8
	private static string get_SplashShownKey() { }

	// RVA: 0x1658CB4 Offset: 0x1658CB4 VA: 0x1658CB4 Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x1658D0C Offset: 0x1658D0C VA: 0x1658D0C Slot: 5
	public override bool Do() { }

	// RVA: 0x1659584 Offset: 0x1659584 VA: 0x1659584 Slot: 6
	public override bool IsDone() { }

	// RVA: 0x1659C58 Offset: 0x1659C58 VA: 0x1659C58
	private void MarkSplashShown() { }

	// RVA: 0x1659928 Offset: 0x1659928 VA: 0x1659928
	private bool OpenSplash() { }

	// RVA: 0x1658E10 Offset: 0x1658E10 VA: 0x1658E10
	private bool ShouldShowSplash() { }

	// RVA: 0x16592D4 Offset: 0x16592D4 VA: 0x16592D4
	private void StartPreDownloadCdn() { }

	// RVA: 0x1659838 Offset: 0x1659838 VA: 0x1659838
	private bool IsAllCdnReady() { }

	// RVA: 0x165A1C4 Offset: 0x165A1C4 VA: 0x165A1C4
	private bool IsRankedMatchMode(uint matchMode) { }

	// RVA: 0x1659D88 Offset: 0x1659D88 VA: 0x1659D88
	private bool IsCurrentRegionOpen() { }

	// RVA: 0x165A0A8 Offset: 0x165A0A8 VA: 0x165A0A8
	private bool IsPlayerLevelBelowTriggerLevel() { }

	// RVA: 0x16598B8 Offset: 0x16598B8 VA: 0x16598B8
	private void Log(string format, object[] args) { }

	// RVA: 0x165A234 Offset: 0x165A234 VA: 0x165A234
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 14568
{

	// Fields
	public AutoTaskLadderMatchSplash <>4__this; // 0x10
	public string cdnBgUrl; // 0x18
	public NetworkDownloadEngine.OnDowloadFinished onDownloadFinished; // 0x20
	public NetworkDownloadEngine.OnDownloadFailed onDownloadFailed; // 0x28

	// Methods

	// RVA: 0x165A22C Offset: 0x165A22C VA: 0x165A22C
	public void .ctor() { }

	// RVA: 0x165A23C Offset: 0x165A23C VA: 0x165A23C
	internal void <StartPreDownloadCdn>b__0(ResultTextureInfo textureInfo) { }

	// RVA: 0x165A2DC Offset: 0x165A2DC VA: 0x165A2DC
	internal void <StartPreDownloadCdn>b__1(CDNDownloadFailedInfo failedInfo) { }
}
