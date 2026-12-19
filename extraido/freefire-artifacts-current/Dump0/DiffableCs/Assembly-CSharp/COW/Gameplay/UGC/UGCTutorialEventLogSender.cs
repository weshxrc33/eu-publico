// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCTutorialEventLogSender // TypeDefIndex: 33229
{

	// Fields
	public const uint TASK_STATUS_ACCEPT = 1;
	public const uint TASK_STATUS_COMPLETE = 2;
	public const uint TASK_STATUS_EXIT = 3;

	// Methods

	// RVA: 0x58C7864 Offset: 0x58C7864 VA: 0x58C7864
	public static void Send(string levelId, string taskId, uint taskStatus, uint durationSeconds) { }

	// RVA: 0x58C7DF4 Offset: 0x58C7DF4 VA: 0x58C7DF4
	private static UIModelSceneEdit.EUGCTutorialEntrySource ResolveEntrySource() { }
}
