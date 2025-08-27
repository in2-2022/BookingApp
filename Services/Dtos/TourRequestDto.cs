using System;

namespace BookingApp.Services.Dtos;

public class TourRequestDto
{
        public int Id { get; set; }                // Jedinstveni identifikator zahteva
        public int TouristId { get; set; }         // ID turiste koji je kreirao zahtev
        public string City { get; set; }           // Grad
        public string Country { get; set; }        // Država
        public string Description { get; set; }    // Opis zahteva
        public string Language { get; set; }       // Jezik
        public int PeopleCount { get; set; }       // Broj ljudi
        public string PeopleInfo { get; set; }     // Informacije o ljudima (ime, prezime, godine)
        public DateTime StartDate { get; set; }    // Početak opsega datuma
        public DateTime EndDate { get; set; }      // Kraj opsega datuma
        public string Status { get; set; }         // Status: Na čekanju / Prihvaćen / Nevažeći
    
}