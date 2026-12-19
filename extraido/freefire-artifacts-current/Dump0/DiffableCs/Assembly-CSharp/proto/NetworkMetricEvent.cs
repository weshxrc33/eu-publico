// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public enum NetworkMetricEvent // TypeDefIndex: 7496
{

	// Fields
	public int value__; // 0x0
	public const NetworkMetricEvent NetworkMetricEvent_NONE = 0;
	public const NetworkMetricEvent NetworkMetricEvent_LOGIN_GS_NETWORK_TIMEOUT = 1;
	public const NetworkMetricEvent NetworkMetricEvent_LOGIN_GS_LOADING_TIMEOUT = 2;
	public const NetworkMetricEvent NetworkMetricEvent_GS_DISCONNECT = 3;
	public const NetworkMetricEvent NetworkMetricEvent_CDN_DOWNLOAD_FAILED = 4;
	public const NetworkMetricEvent NetworkMetricEvent_GCS_UPLOAD_FAILED = 5;
}
