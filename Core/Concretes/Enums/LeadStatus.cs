using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.Enums
{
	public enum LeadStatus
	{
		[Display(Name = "Yeni")]
		New = 1,

		[Display(Name = "Görüşme Yapıldı")]
		Contacted = 2,

		[Display(Name = "Nitelikli")]
		Qualified = 3,

		[Display(Name = "Teklif Verildi")]
		Proposal = 4,

		[Display(Name = "Müzakere")]
		Negotiation = 5,

		[Display(Name = "Müşteriye Dönüştürüldü")]
		Converted = 6,

		[Display(Name = "Kaybedildi" )]
		Lost = 7,
	}
}
