namespace Scout.Connection
{
    public class ServerProperties
    {
        public static ServerProperties Instance { get; } = new ServerProperties();
        private string _status = "Disconnected";
        public string Status { get { UpdateStatus(); return _status; } set { _status = value; } }
        public int MsPing { get; set; } = -1;

        public void UpdateStatus()
        {
            try
            {
                var response = HttpClientHolder.GetStatus().Result;

                Status = response;
            }
            catch
            {
                Status = "Offline";
            }
        }
    }
}
