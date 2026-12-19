// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public enum HttpRequestState // TypeDefIndex: 39045
{

	// Fields
	public int value__; // 0x0
	public const HttpRequestState NotSend = 0;
	public const HttpRequestState WaitResponse = 1;
	public const HttpRequestState WaitDeserializeinThread = 2;
	public const HttpRequestState Notify = 3;
	public const HttpRequestState Done = 4;
}
