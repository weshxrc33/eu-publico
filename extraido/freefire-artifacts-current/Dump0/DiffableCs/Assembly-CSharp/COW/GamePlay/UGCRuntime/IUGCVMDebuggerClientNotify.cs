// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCVMDebuggerClientNotify // TypeDefIndex: 38338
{

	// Methods

	//  Slot: 0
	public abstract void NotifyDebuggerReady();

	//  Slot: 1
	public abstract void NotifyClientBreaked(ulong userid, int debuggerCtxID, HJOMBGEIKCP code);

	//  Slot: 2
	public abstract void NotifyClientContextSuspend(ulong userid, int debuggerCtxID);

	//  Slot: 3
	public abstract void NotifyClientVariableValue(ulong userid, int debuggerCtxID, List<string> varNameList, List<string> varValueList, List<sbyte> varTypeList);

	//  Slot: 4
	public abstract void NotifyClientCodeParam(ulong userid, int debuggerCtxID, List<PCLJHDFDPKE> variables, List<string> callStack);

	//  Slot: 5
	public abstract void NotifyClientConsoleLog(ulong userid, string codeID, int logType, string logText, bool isSystemLog, string locText, List<string> locTextParams);

	//  Slot: 6
	public abstract void NotifyClientCmd(ulong userid, int cmd);

	//  Slot: 7
	public abstract void NotifyClientDebugInfomation(ulong userid, Dictionary<string, UGCVMDebuggerBreakPointStatus> breakpoints);

	//  Slot: 8
	public abstract void NotifyClientAssertLog(string codeID, string logText, bool assertResult, string graphName);
}
