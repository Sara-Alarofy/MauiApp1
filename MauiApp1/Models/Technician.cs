using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1.Models
{
    public class Technician
    {

        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Specialty { get; set; } = "";
        public double Rating { get; set; }
        public string Avatar { get; set; } = "";
    }
}
