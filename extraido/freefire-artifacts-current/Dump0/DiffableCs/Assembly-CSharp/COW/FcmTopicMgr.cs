// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class FcmTopicMgr // TypeDefIndex: 13490
{

	// Fields
	private static FcmTopicMgr _I; // 0x0
	private FcmTopicMgr.FCMTask _PendingTask; // 0x10
	private LinkedList<FcmTopicMgr.FCMTask> _QueuedTasks; // 0x18
	private bool _isTaskQueueBlocked; // 0x20
	private const string PLAYER_PREFS_KEY_FCM_TOPIC_UPDATE_RETRY_INTERVAL = "RNM_FCM_TOPIC_UPDATE_RETRY_INTERVAL";
	private const string PLAYER_PREFS_KEY_FCM_TOPIC_UPDATE_FAILED_AT = "RNM_FCM_TOPIC_UPDATE_FAILED_AT";
	private uint _TopicUpdateRetryDelayCallID; // 0x24
	private uint _TopicTaskTimeoutDelayCallID; // 0x28
	private const string ERROR_TOPIC_TIMEOUT = "TIMEOUT";

	// Properties
	public static FcmTopicMgr I { get; }
	public FcmTopicMgr.FCMTask PendingTask { get; }
	public int TopicUpdateRetryInterval { get; set; }
	public ulong TopicUpdateFailedAt { get; set; }
	public bool TopicTaskTimeout { get; }

	// Methods

	// RVA: 0x5A7FD0C Offset: 0x5A7FD0C VA: 0x5A7FD0C
	private void .ctor() { }

	// RVA: 0x5A7FD98 Offset: 0x5A7FD98 VA: 0x5A7FD98
	public static FcmTopicMgr get_I() { }

	// RVA: 0x5A7FEE4 Offset: 0x5A7FEE4 VA: 0x5A7FEE4
	private void ShowDebugTips(string tips) { }

	// RVA: 0x5A7FF40 Offset: 0x5A7FF40 VA: 0x5A7FF40
	public FcmTopicMgr.FCMTask get_PendingTask() { }

	// RVA: 0x5A7FF98 Offset: 0x5A7FF98 VA: 0x5A7FF98
	public void BlockTaskQueue(bool blocked) { }

	// RVA: 0x5A80CB4 Offset: 0x5A80CB4 VA: 0x5A80CB4
	public int get_TopicUpdateRetryInterval() { }

	// RVA: 0x5A80E30 Offset: 0x5A80E30 VA: 0x5A80E30
	private void set_TopicUpdateRetryInterval(int value) { }

	// RVA: 0x5A80FA4 Offset: 0x5A80FA4 VA: 0x5A80FA4
	public ulong get_TopicUpdateFailedAt() { }

	// RVA: 0x5A810A0 Offset: 0x5A810A0 VA: 0x5A810A0
	private void set_TopicUpdateFailedAt(ulong value) { }

	// RVA: 0x5A81188 Offset: 0x5A81188 VA: 0x5A81188
	private void TopicUpdateRetryInterval_Double() { }

	// RVA: 0x5A8139C Offset: 0x5A8139C VA: 0x5A8139C
	private void TopicUpdateRetryInterval_Half() { }

	// RVA: 0x5A815B4 Offset: 0x5A815B4 VA: 0x5A815B4
	private void TopicUpdateRetryInterval_Reset() { }

	// RVA: 0x5A817C8 Offset: 0x5A817C8 VA: 0x5A817C8
	private void CancelTopicUpdateRetry() { }

	// RVA: 0x5A81A30 Offset: 0x5A81A30 VA: 0x5A81A30
	private void TopicUpdateRetry() { }

	// RVA: 0x5A81DB0 Offset: 0x5A81DB0 VA: 0x5A81DB0
	private void RetryOrContinue() { }

	// RVA: 0x5A823C4 Offset: 0x5A823C4 VA: 0x5A823C4
	public void QueueSubscribeTopicsFirst(Dictionary<string, string> topics) { }

	// RVA: 0x5A82828 Offset: 0x5A82828 VA: 0x5A82828
	public void SubscribeTopic(string topicKey, string topicValue) { }

	// RVA: 0x5A82A0C Offset: 0x5A82A0C VA: 0x5A82A0C
	private void _OnSubscribedTopic(FcmTopicMgr.TopicTask topicTask, string topic, bool isOK, string error) { }

	// RVA: 0x5A8305C Offset: 0x5A8305C VA: 0x5A8305C
	public void UnsubscribeTopic(string topicKey, string topicValue) { }

	// RVA: 0x5A83314 Offset: 0x5A83314 VA: 0x5A83314
	private void _OnUnsubscribedTopic(FcmTopicMgr.TopicTask topicTask, string topic, bool isOK, string error) { }

	// RVA: 0x5A83624 Offset: 0x5A83624 VA: 0x5A83624
	public void TriggerTaskQueue() { }

	// RVA: 0x5A83680 Offset: 0x5A83680 VA: 0x5A83680
	public void ExpectTokenChange() { }

	// RVA: 0x5A80158 Offset: 0x5A80158 VA: 0x5A80158
	private void _ProcessTaskQueue(bool canWait = true) { }

	// RVA: 0x5A81B78 Offset: 0x5A81B78 VA: 0x5A81B78
	private void _ProcessTask(FcmTopicMgr.FCMTask task) { }

	// RVA: 0x5A83B68 Offset: 0x5A83B68 VA: 0x5A83B68
	public bool get_TopicTaskTimeout() { }

	// RVA: 0x5A83848 Offset: 0x5A83848 VA: 0x5A83848
	private void PerhapsSetupTopicTaskTimeout() { }

	// RVA: 0x5A82E54 Offset: 0x5A82E54 VA: 0x5A82E54
	private void PerhapsCancelTopicTaskTimeout() { }

	// RVA: 0x5A836E0 Offset: 0x5A836E0 VA: 0x5A836E0
	private void ClearPendingTopicTask() { }

	// RVA: 0x5A83C14 Offset: 0x5A83C14 VA: 0x5A83C14
	private void _TopicTaskTimeout() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FCMTask // TypeDefIndex: 13487
{

	// Fields
	[CompilerGenerated]
	private FcmTopicMgr.FCMTask.TaskType <Type>k__BackingField; // 0x10

	// Properties
	public FcmTopicMgr.FCMTask.TaskType Type { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5A83EE0 Offset: 0x5A83EE0 VA: 0x5A83EE0
	public FcmTopicMgr.FCMTask.TaskType get_Type() { }

	[CompilerGenerated]
	// RVA: 0x5A83EE8 Offset: 0x5A83EE8 VA: 0x5A83EE8
	protected void set_Type(FcmTopicMgr.FCMTask.TaskType value) { }

	// RVA: 0x5A83EF0 Offset: 0x5A83EF0 VA: 0x5A83EF0 Slot: 4
	public virtual string IdentifySelf() { }

	// RVA: 0x5A82D08 Offset: 0x5A82D08 VA: 0x5A82D08
	public static bool IsEqual(FcmTopicMgr.FCMTask a, FcmTopicMgr.FCMTask b) { }

	// RVA: 0x5A83FBC Offset: 0x5A83FBC VA: 0x5A83FBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TaskType // TypeDefIndex: 13486
{

	// Fields
	public int value__; // 0x0
	public const FcmTopicMgr.FCMTask.TaskType ForceUpdateToken = 0;
	public const FcmTopicMgr.FCMTask.TaskType DeleteToken = 1;
	public const FcmTopicMgr.FCMTask.TaskType GetToken = 2;
	public const FcmTopicMgr.FCMTask.TaskType SubscribeTopic = 3;
	public const FcmTopicMgr.FCMTask.TaskType UnsubscribeTopic = 4;
	public const FcmTopicMgr.FCMTask.TaskType Wait = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TopicTask : FcmTopicMgr.FCMTask // TypeDefIndex: 13488
{

	// Fields
	[CompilerGenerated]
	private string <TopicKey>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <TopicValue>k__BackingField; // 0x20

	// Properties
	public string TopicKey { get; set; }
	public string TopicValue { get; set; }

	// Methods

	// RVA: 0x5A83FC4 Offset: 0x5A83FC4 VA: 0x5A83FC4
	private void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x5A83FCC Offset: 0x5A83FCC VA: 0x5A83FCC
	public string get_TopicKey() { }

	[CompilerGenerated]
	// RVA: 0x5A83FD4 Offset: 0x5A83FD4 VA: 0x5A83FD4
	private void set_TopicKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x5A83FDC Offset: 0x5A83FDC VA: 0x5A83FDC
	public string get_TopicValue() { }

	[CompilerGenerated]
	// RVA: 0x5A83FE4 Offset: 0x5A83FE4 VA: 0x5A83FE4
	private void set_TopicValue(string value) { }

	// RVA: 0x5A82754 Offset: 0x5A82754 VA: 0x5A82754
	public static FcmTopicMgr.TopicTask SubscribeTopic(string topicKey, string topicValue) { }

	// RVA: 0x5A83240 Offset: 0x5A83240 VA: 0x5A83240
	public static FcmTopicMgr.TopicTask UnsubscribeTopic(string topicKey, string topicValue) { }

	// RVA: 0x5A83FEC Offset: 0x5A83FEC VA: 0x5A83FEC Slot: 4
	public override string IdentifySelf() { }

	// RVA: 0x5A840BC Offset: 0x5A840BC VA: 0x5A840BC
	public string <>iFixBaseProxy_IdentifySelf() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class WaitTask : FcmTopicMgr.FCMTask // TypeDefIndex: 13489
{

	// Fields
	[CompilerGenerated]
	private ulong <Since>k__BackingField; // 0x18
	[CompilerGenerated]
	private float <Seconds>k__BackingField; // 0x20
	[CompilerGenerated]
	private FcmTopicMgr.FCMTask <Pending>k__BackingField; // 0x28

	// Properties
	public ulong Since { get; set; }
	public float Seconds { get; set; }
	public FcmTopicMgr.FCMTask Pending { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5A840C0 Offset: 0x5A840C0 VA: 0x5A840C0
	public ulong get_Since() { }

	[CompilerGenerated]
	// RVA: 0x5A840C8 Offset: 0x5A840C8 VA: 0x5A840C8
	private void set_Since(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x5A840D0 Offset: 0x5A840D0 VA: 0x5A840D0
	public float get_Seconds() { }

	[CompilerGenerated]
	// RVA: 0x5A840D8 Offset: 0x5A840D8 VA: 0x5A840D8
	private void set_Seconds(float value) { }

	[CompilerGenerated]
	// RVA: 0x5A840E0 Offset: 0x5A840E0 VA: 0x5A840E0
	public FcmTopicMgr.FCMTask get_Pending() { }

	[CompilerGenerated]
	// RVA: 0x5A840E8 Offset: 0x5A840E8 VA: 0x5A840E8
	private void set_Pending(FcmTopicMgr.FCMTask value) { }

	// RVA: 0x5A840F0 Offset: 0x5A840F0 VA: 0x5A840F0
	private void .ctor() { }

	// RVA: 0x5A840F8 Offset: 0x5A840F8 VA: 0x5A840F8 Slot: 4
	public override string IdentifySelf() { }

	// RVA: 0x5A822EC Offset: 0x5A822EC VA: 0x5A822EC
	public static FcmTopicMgr.WaitTask Wait(ulong since, float seconds, FcmTopicMgr.FCMTask pending) { }

	// RVA: 0x5A84298 Offset: 0x5A84298 VA: 0x5A84298
	public string <>iFixBaseProxy_IdentifySelf() { }
}
