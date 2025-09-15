using System.Diagnostics;

namespace laba1systemPO;

public class ProcessProvider : IProcessProvider
{
	private int currentUserId = Process.GetCurrentProcess().SessionId;
	public ProcessData[] GetProcessData()
	{
		var processes = Process.GetProcesses();
		ProcessData[] processData = new ProcessData[processes.Length];

		for (int i = 0; i < processData.Length; i++)
		{
			ProcessData nextProcess = new ProcessData()
			{
				ID = processes[i].Id,
				Memory = processes[i].PagedMemorySize64,
				Priority = processes[i].BasePriority,
				ProcessName = processes[i].ProcessName,
				UserName = GetProcessOwner(processes[i])
			};
			processData[i] = nextProcess;

			int threadNum = 0;
			foreach (ProcessThread thread in processes[i].Threads)
			{
				threadNum++;
				processData[i].Threads.Add(new ThreadData()
				{
					Id = thread.Id,
					Priority = thread.BasePriority,
					Name = processes[i].ProcessName + "Thread" + threadNum
				});
			}
		}

		return processData;
	}	

	private string GetProcessOwner(Process process)
	{
		//int currentUser = Process.GetCurrentProcess().SessionId;

		if (process.SessionId == currentUserId)
			return "User";
		return "system";
	}
}