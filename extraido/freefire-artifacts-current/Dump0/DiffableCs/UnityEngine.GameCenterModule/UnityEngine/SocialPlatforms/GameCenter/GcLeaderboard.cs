// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.GameCenter
[NativeHeader("Modules/GameCenter/Public/GameCenterScriptingGlue.h")]
internal class GcLeaderboard // TypeDefIndex: 44319
{

	// Fields
	private IntPtr m_InternalLeaderboard; // 0x10
	private Leaderboard m_GenericLeaderboard; // 0x18

	// Methods

	// RVA: 0x8DD4BC4 Offset: 0x8DD4BC4 VA: 0x8DD4BC4
	internal void .ctor(Leaderboard board) { }

	// RVA: 0x8DD5BE8 Offset: 0x8DD5BE8 VA: 0x8DD5BE8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8DD4F28 Offset: 0x8DD4F28 VA: 0x8DD4F28
	internal bool Contains(Leaderboard board) { }

	// RVA: 0x8DD5D04 Offset: 0x8DD5D04 VA: 0x8DD5D04
	internal void SetScores(GcScoreData[] scoreDatas) { }

	// RVA: 0x8DD5E40 Offset: 0x8DD5E40 VA: 0x8DD5E40
	internal void SetLocalScore(GcScoreData scoreData) { }

	// RVA: 0x8DD5E80 Offset: 0x8DD5E80 VA: 0x8DD5E80
	internal void SetMaxRange(uint maxRange) { }

	// RVA: 0x8DD5E90 Offset: 0x8DD5E90 VA: 0x8DD5E90
	internal void SetTitle(string title) { }

	// RVA: 0x8DD4BF8 Offset: 0x8DD4BF8 VA: 0x8DD4BF8
	internal void Internal_LoadScores(string category, int from, int count, string[] userIDs, int playerScope, int timeScope, object callback) { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter")]
	// RVA: 0x8DD5EA4 Offset: 0x8DD5EA4 VA: 0x8DD5EA4
	private static IntPtr GcLeaderboard_LoadScores(object self, string category, int from, int count, string[] userIDs, int playerScope, int timeScope, object callback) { }

	// RVA: 0x8DD4F38 Offset: 0x8DD4F38 VA: 0x8DD4F38
	internal bool Loading() { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter")]
	// RVA: 0x8DD5F40 Offset: 0x8DD5F40 VA: 0x8DD5F40
	private static bool GcLeaderboard_Loading(IntPtr leaderboard) { }

	// RVA: 0x8DD5CB0 Offset: 0x8DD5CB0 VA: 0x8DD5CB0
	internal void Dispose() { }

	[StaticAccessor("GameCenter")]
	[NativeConditional(<IsFreeFunction>k__BackingField = , rightDoor = , <Optional>k__BackingField = , , )]
	[NativeMethod(doorLightRed = , <Name>k__BackingField = , <IsThreadSafe>k__BackingField = , <IsThreadSafe>k__BackingField = )]
	// RVA: 0x8DD5F90 Offset: 0x8DD5F90 VA: 0x8DD5F90
	private static void GcLeaderboard_Dispose(IntPtr leaderboard) { }
}
