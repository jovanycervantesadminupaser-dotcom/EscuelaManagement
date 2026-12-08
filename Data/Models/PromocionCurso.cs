using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;

namespace EscuelaManagement.Data.Models
{
    [FirestoreData]
    public class PromocionCurso
    {
        [FirestoreDocumentId]
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string CursoId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string CursoNombre { get; set; } = string.Empty;

        [FirestoreProperty]
        public string NombrePromocion { get; set; } = string.Empty;

        [FirestoreProperty]
        public DateTime FechaInicio { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime FechaFin { get; set; } = DateTime.UtcNow.AddDays(15);

        [FirestoreProperty]
        public bool Activa { get; set; } = true;

        [FirestoreProperty]
        public List<PlazoPromocion> Plazos { get; set; } = new();

        public bool EstaVigente
        {
            get
            {
                if (!Activa) return false;
                var tz = TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");
                var hoy = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;
                return hoy >= FechaInicio.Date && hoy <= FechaFin.Date;
            }
        }
    }

    [FirestoreData]
    public class PlazoPromocion
    {
        [FirestoreProperty]
        public string NombrePlazo { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Frecuencia { get; set; } = "Mensual";

        [FirestoreProperty]
        public int NumeroPagos { get; set; } = 1;

        [FirestoreProperty]
        public double MontoInscripcion { get; set; } = 0;

        [FirestoreProperty]
        public double MontoParcialidad { get; set; } = 0;

        [FirestoreProperty]
        public double TotalPromocion => Math.Round(MontoInscripcion + (NumeroPagos * MontoParcialidad), 2);
    }
}