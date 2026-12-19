// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCDebgguerNotifyNull : IUGCVMDebuggerClientNotify // TypeDefIndex: 38339
{

	// Methods

	// RVA: 0x6F78D60 Offset: 0x6F78D60 VA: 0x6F78D60 Slot: 4
	public void NotifyDebuggerReady() { }

	// RVA: 0x6F78DBC Offset: 0x6F78DBC VA: 0x6F78DBC Slot: 5
	public void NotifyClientBreaked(ulong userid, int debuggerCtxID, HJOMBGEIKCP code) { }

	// RVA: 0x6F78E3C Offset: 0x6F78E3C VA: 0x6F78E3C Slot: 6
	public void NotifyClientContextSuspend(ulong userid, int debuggerCtxID) { }

	// RVA: 0x6F78EB4 Offset: 0x6F78EB4 VA: 0x6F78EB4 Slot: 7
	public void NotifyClientVariableValue(ulong userid, int debuggerCtxID, List<string> varNameList, List<string> varValueList, List<sbyte> varTypeList) { }

	// RVA: 0x6F78F50 Offset: 0x6F78F50 VA: 0x6F78F50 Slot: 8
	public void NotifyClientCodeParam(ulong userid, int debuggerCtxID, List<PCLJHDFDPKE> variables, List<string> callStack) { }

	// RVA: 0x6F78FE4 Offset: 0x6F78FE4 VA: 0x6F78FE4 Slot: 9
	public void NotifyClientConsoleLog(ulong userid, string codeID, int logType, string logText, bool isSystemLog, string locText, List<string> locTextParams) { }

	// RVA: 0x6F7908C Offset: 0x6F7908C VA: 0x6F7908C Slot: 12
	public void NotifyClientAssertLog(string codeID, string logText, bool assertResult, string graphName) { }

	// RVA: 0x6F79120 Offset: 0x6F79120 VA: 0x6F79120 Slot: 10
	public void NotifyClientCmd(ulong userid, int cmd) { }

	// RVA: 0x6F79198 Offset: 0x6F79198 VA: 0x6F79198 Slot: 11
	public void NotifyClientDebugInfomation(ulong userid, Dictionary<string, UGCVMDebuggerBreakPointStatus> breakpoints) { }

	// RVA: 0x6F79210 Offset: 0x6F79210 VA: 0x6F79210
	public void .ctor() { }
}
