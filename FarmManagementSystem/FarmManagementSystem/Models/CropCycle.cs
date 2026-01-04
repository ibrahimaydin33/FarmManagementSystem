using System;

namespace FarmManagementSystem.Models
{
    // Bu sınıf Veritabanındaki "CropCycles" tablosunun karşılığıdır.
    public class CropCycle
    {
        public int CycleID { get; set; }
        public int FieldID { get; set; }        // Hangi tarlaya ait?
        public string CropName { get; set; }    // Ürün Adı
        public DateTime PlantingDate { get; set; } // Ekim Tarihi
        public bool IsHarvested { get; set; }   // Hasat edildi mi?
    }
}