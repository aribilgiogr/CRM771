using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.Enums
{
	public enum OpportunityStatus
	{
		[Display(Name = "Açık")]
		Open = 1,

		[Display(Name = "Kazanıldı")]
		Won = 2,

		[Display(Name = "Kaybedildi")]
		Lost = 3,

	}
}
