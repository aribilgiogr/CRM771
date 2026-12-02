using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.Enums
{
	public enum LeadSource
	{
		[Display(Name = "Web Sitesi")]
		Website = 1,

		[Display(Name = "Referans")]
		Refferal = 2,

		[Display(Name = "Kampanya")]
		Campaing = 3,

		[Display(Name = "Fuar")]
		TradeShow = 4,

		[Display(Name = "Sosyal Medya")]
		SocialMedia = 5,

		[Display(Name = "Soğuk Arama")]
		ColdCall = 6,

		[Display(Name = "İş Ortakları")]
		Partner = 7,

		[Display(Name = "Diğer")]
		Other = 8,
	}
}
