using ExamenPractico.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace ExamenPractico.Controllers
{
    public class AcrCloudController : Controller
    {
        private const string host = "identify-us-west-2.acrcloud.com"; 
        private const string accessKey = "7f4acad53d028465522b308adbab7c62";
        private const string accessSecret = "ZaViqOgA8h3jr1B92DfHiw5zJ1VkKol2cpQTLjmX";

        public ActionResult General()
        {
            return View();
        }



        [HttpPost]
        public ActionResult Details(HttpPostedFileBase audioFile)
        {
            if (audioFile == null || audioFile.ContentLength == 0)
            {
                ModelState.AddModelError("", "No se subió ningún archivo de audio.");
                return View("General");
            }

            try
            {
                byte[] audioBytes;
                using (var ms = new System.IO.MemoryStream())
                {
                    audioFile.InputStream.CopyTo(ms);
                    audioBytes = ms.ToArray();
                }

                string httpMethod = "POST";
                string httpUri = "/v1/identify";
                string dataType = "audio";
                string signatureVersion = "1";
                long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                string stringToSign = $"{httpMethod}\n{httpUri}\n{accessKey}\n{dataType}\n{signatureVersion}\n{timestamp}";
                string signature;
                using (var hmac = new HMACSHA1(Encoding.UTF8.GetBytes(accessSecret)))
                {
                    byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(stringToSign));
                    signature = Convert.ToBase64String(hash);
                }

                using (var client = new HttpClient())
                using (var content = new MultipartFormDataContent())
                {
                    content.Add(new ByteArrayContent(audioBytes), "sample", "audio.wav");
                    content.Add(new StringContent(accessKey), "access_key");
                    content.Add(new StringContent(dataType), "data_type");
                    content.Add(new StringContent(signatureVersion), "signature_version");
                    content.Add(new StringContent(signature), "signature");
                    content.Add(new StringContent(timestamp.ToString()), "timestamp");

                    var response = client.PostAsync($"https://{host}/v1/identify", content).Result;
                    string jsonResponse = response.Content.ReadAsStringAsync().Result;

                    var jObj = JObject.Parse(jsonResponse);
                    var music = jObj["metadata"]?["music"]?.FirstOrDefault();

                    if (music == null)
                    {
                        var errorCancion = new Cancion { title = "No se pudo reconocer la canción" };
                        return View(errorCancion);
                    }

                    var cancion = new Cancion
                    {
                        title = (string)music["title"] ?? "",
                        artists = music["artists"]?.Select(a => (string)a["name"]).ToList() ?? new List<string>(),
                        album = (string)music["album"]?["name"] ?? "",
                        genres = music["genres"]?.Select(g => (string)g["name"]).ToList() ?? new List<string>(),
                        release_date = (string)music["release_date"] ?? "",
                        duration_ms = (int?)music["duration_ms"] ?? 0
                    };

                    return View(cancion);
                }
            }
            catch (Exception ex)
            {
                var errorCancion = new Cancion { title = $"Error: {ex.Message}" };
                return View(errorCancion);
            }
        }
    }
}
