using ArcherSolutionsServer.Connection.Sessions;

namespace ArcherSolutionsServer.Connection.AuthRequest
{
    public class RequestManager
    {
        public List<Request> PendingRequests { get; private set; } = new List<Request>();
        private static RequestManager _instance = new RequestManager();
        public static RequestManager Instance => _instance;
        private RequestManager() { }
        public Request? GetRequestByRequestId(string requestId)
        {
            return PendingRequests.FirstOrDefault(r => r.RequestId == requestId);
        }

        public int ApproveRequest(string requestId)
        {
            var request = GetRequestByRequestId(requestId);
            if (request != null)
            {
                var Session = Sessions.SessionManager.Instance.GetSessionByProperty("HWID", request.HWID) as Sessions.Session;
                if (Session != null)
                {
                    return 0;
                }
                request.Approved = true;
                var newSession = new Session(pcName: request.PcName, ipAddress: request.IpAddress, hwid: request.HWID) { SessionId = Guid.NewGuid().ToString() };
                SessionManager.Instance.AddSession(newSession);
                PendingRequests.Remove(request);
                return 1;
            }
            return -1;
        }
        public void AddRequest(Request request)
        {
            PendingRequests.Add(request);
        }
        public void RemoveRequest(Request request)
        {
            if (PendingRequests.Contains(request))
                PendingRequests.Remove(request);
        }
        public Request? GetRequestByPcName(string pcName)
        {
            return PendingRequests.FirstOrDefault(r => r.PcName == pcName);
        }
        public override string ToString()
        {
            return $"PendingRequests Count: {PendingRequests.Count}";
        }
    }
}
