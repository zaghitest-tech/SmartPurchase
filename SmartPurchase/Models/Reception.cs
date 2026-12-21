using System.ComponentModel.DataAnnotations;

namespace SmartPurchase.Models
{
    // كيمثل وصل استلام البضاعة ملي كيجيبها المورد للشركة
    public class Reception
    {
        public int Id { get; set; }

        // رقم وصل الاستلام (مثلاً: "REC-2026-001")
        [Required, StringLength(30)]
        public string NumeroReception { get; set; } = string.Empty;

        // تاريخ وساعة وصول السلعة
        public DateTime DateReception { get; set; } = DateTime.Now;

        // ملاحظات اختيارية (مثلاً: "السلعة سليمة" أو "باقي 2 حواسيب الأسبوع الجاي")
        [StringLength(300)]
        public string? Observation { get; set; }

        // المفتاح الأجنبي: هاد الاستلام تابع لـ أشمن أمر شراء (Commande)؟
        public int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        // شكون Agent d'achat اللي استلم السلعة وأكّدها؟
        public int AgentAchatId { get; set; }
        public AgentAchat? AgentAchat { get; set; }

        // علاقة 1..* : المنتجات والكميات اللي وصلات فعلياً فهاد الاستلام
        public ICollection<LigneReception> Lignes { get; set; } = new List<LigneReception>();
    }
}