using System;

namespace FarmManagementSystem.Models
{
    // Bu sınıf Veritabanındaki "Expenses" tablosunun karşılığıdır.
    public class Expense
    {
        public int ExpenseID { get; set; }
        public int CycleID { get; set; }        // Hangi ekim dönemine ait?
        public string ExpenseType { get; set; } // Gider Türü (Gübre, Mazot...)
        public decimal Amount { get; set; }     // Tutar
        public DateTime ExpenseDate { get; set; } // Tarih
    }
}