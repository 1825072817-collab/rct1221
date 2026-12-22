using Drug.AppInterface;

namespace Drug.AppWin.Insurance;

public interface IInsureMainApp
{
	ISystemProfile ParaSystem { get; }

	ILogInfo OprLogIn { get; }

	IDBAccesser Accesser { get; }

	AuxAccesser DataClient { get; }

	InsureClient ClientYB { get; }
}
