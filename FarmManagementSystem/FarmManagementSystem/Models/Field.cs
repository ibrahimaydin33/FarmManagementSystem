using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmManagementSystem.Models
{
    // Bu sınıf Veritabanındaki "Fields" tablosunun karşılığıdır.
    public class Field
    {
        public int FieldID { get; set; }        // Tarlanın Kimlik Numarası
        public string FieldName { get; set; }   // Tarlanın Adı
        public decimal FieldSize { get; set; }  // Boyutu (Dönüm)
        public string Location { get; set; }    // Konumu

        // Bu tarlanın adını ComboBox'ta (Listede) göstermek için bu ayarı yapıyoruz:
        public override string ToString()
        {
            return FieldName;
        }
    }
}