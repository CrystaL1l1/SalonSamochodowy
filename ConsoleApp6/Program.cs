using System;
namespace SalonSamochodowy
{
    Auto samochod = new(500000.00, "c", "BMW", 2024);
    public class Auto
    {
        public double Cena { get; set; }
        public string Model { get; set; }
        public string Marka { get; set; }
        public int Rocznik { get; set; }
        private int Przebieg;
        private bool czyJedzie;

        public Auto (double cena, string model, string marka, int rocznik, int poczatkowyPrzebieg = 0)
        {
            Cena = cena;
            Model = model;
            Marka = marka;
            Rocznik = rocznik;
            Przebieg = poczatkowyPrzebieg;
        }
    }
}