using OctWeatherAPIDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace OctWeatherAPIDemo.Controllers
{
    public class WeatherController : Controller
    {
        // GET: Weather
        public ActionResult WeatherInforamtion( myWeatherInfo obj)
        {
          

            return View(obj);
        }
        public ActionResult ReadWeather()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ReadWeather(CityDetails cd)
        {
            String APIKey = "6a3677717dd87d95df81ca0919c06739";

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://api.openweathermap.org/data/2.5/weather");

            var response = client.GetAsync("weather?lat=" + cd.Latitude + "&lon=" + cd.Longitude + "&appid=" + APIKey);

            response.Wait();

            var test = response.Result;
            myWeatherInfo ob1=null ;
            if (test.IsSuccessStatusCode)
            {
                var temp = test.Content.ReadAsStringAsync();
                temp.Wait();

                var r = temp.Result;//json object in the form of string

                 ob1 = JsonConvert.DeserializeObject<myWeatherInfo>(r);
            }
         // List<myWeatherInfo> mwiLIst = new List<myWeatherInfo>() { obj };
            // return View("WeatherInforamtion", obj);
            return RedirectToAction("WeatherInforamtion", ob1);
        }
    }
}