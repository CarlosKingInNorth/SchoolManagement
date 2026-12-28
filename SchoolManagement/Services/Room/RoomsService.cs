using SchoolManagementLib;
using SchoolManagementLib.Room;

namespace SchoolManagement.Services.Room
{
    public class RoomsService : IRooms
    {
        private readonly HttpClient oHttpClient;
        public RoomsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Rooms>> GetAllRooms()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Rooms>>("api/Rooms");
                return result ?? new List<Rooms>();
            }
            catch (HttpRequestException)
            {
                return new List<Rooms>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Rooms item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Rooms/", item);
                if (response.IsSuccessStatusCode)
                    oResult = await response.Content.ReadFromJsonAsync<Resultat>();
                else
                    oResult.Result = "A connection error occurred";
            }
            catch (Exception ex)
            {
                oResult.Result = ex.Message;
            }
            return oResult;
        }
    }
}
