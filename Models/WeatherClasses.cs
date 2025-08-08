using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OctWeatherAPIDemo.Models
{
  public  class main
    {
        public int pressure { get; set; }
        public int humidity { get; set; }
        public int sea_level { get; set; }
    }
   public class myWeatherInfo
    {
        public String name { get; set; }
        public int id { get; set; }
        public main main { get; set; }

    }
   
}