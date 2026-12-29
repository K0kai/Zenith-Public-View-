using System.Diagnostics;

namespace Scout.Connection
{
    internal static class AuthTokenGenerator
    {
        public static async Task<int> SendTokenValidationRequest()
        {
            try
            {
                var response = await HttpClientHolder.ValidateAccess();

                if (response == System.Net.HttpStatusCode.OK)
                    return 1;
            }
            catch
            {
                var response = await HttpClientHolder.RequestAccess();
                if (response != System.Net.HttpStatusCode.OK)
                {
                    Debug.WriteLine("Failed to request access");
                    return -1;
                }

                response = await HttpClientHolder.ValidateAccess();
                if (response == System.Net.HttpStatusCode.OK)
                    return 1;
                else if (response == System.Net.HttpStatusCode.Unauthorized)
                {
                    Debug.WriteLine("Unauthorized");
                    return 0;
                }
                Debug.WriteLine("Bad request");
                return -1;
            }            
            return 0;
        }



    }
}
