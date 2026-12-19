// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface PingCounterInterface // TypeDefIndex: 38894
{

	// Methods

	//  Slot: 0
	public abstract void PingSent(int sendCount);

	//  Slot: 1
	public abstract void PushPingPack(int sendCount);

	//  Slot: 2
	public abstract void GetCurrentPingStatus(out int ping, out int a500);

	//  Slot: 3
	public abstract void Clear();

	//  Slot: 4
	public abstract int CurrentPingValue();

	//  Slot: 5
	public abstract void StartCountToServer();

	//  Slot: 6
	public abstract void PopPingToServer(out int average, out int max, out int avgB500, out int count100200, out int count200300, out int count300400, out int count400500, out int countA500, out int total);

	//  Slot: 7
	public abstract void GetPingInfo(out int average, out int max, out int avgB500, out int count100200, out int count200300, out int count300400, out int count400500, out int countA500, out int total);

	//  Slot: 8
	public abstract void SetParams(double interval, int count);

	//  Slot: 9
	public abstract void SetPingMax(int pingMax);

	//  Slot: 10
	public abstract double GetPingInterval();

	//  Slot: 11
	public abstract int GetLastPushPingValue();
}
