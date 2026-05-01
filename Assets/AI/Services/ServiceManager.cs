using System.Collections.Generic;

public class ServiceManager
{
    List<IMonitor> services = new List<IMonitor>();

    public void AddService(IMonitor service)
    {
        services.Add(service);
    }

    public void RemoveService(IMonitor service)
    {
        services.Remove(service);
    }

    public void RunServices()
    {
        foreach (IMonitor service in services)
        {
            service.Monitor();
        }
    }
}
