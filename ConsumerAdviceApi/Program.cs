using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

class Program
{
    static async Task Main(string[] args)
    {
        string url = "https://api.adviceslip.com/advice";

        using (HttpClient client = new HttpClient())
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<AdviceResponse>(json);

                Console.WriteLine("Conselho de Hoje:");
                Console.WriteLine(data.slip.advice);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
        }
    }
}

public class AdviceResponse
{
    public Slip slip { get; set; }
}

public class Slip
{
    public string advice { get; set; }
}
