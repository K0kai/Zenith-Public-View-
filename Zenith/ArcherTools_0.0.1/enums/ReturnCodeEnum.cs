namespace ArcherTools_0._0._1.enums
{
    public static class ReturnCodeEnum
    {
        public enum ReturnCode
        {
            Success = 0,
            FileNotFound = 1,
            AccessDenied = 2,
            InvalidInput = 3,
            WindowNotFound = 4,
            InvalidCfgData = 5,
            DataNotMatching = 6,
            TaskCancelled = 7,
            ExceptionThrown = 8,
            PowerHouseNotRunning = 9,
            None = 254,
            UnknownError = 255
        }
    }
}

