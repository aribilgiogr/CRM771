using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.Enums
{
	public enum CustomerStatus
	{
		[Display(Name ="Potansiyel")]
		Potential = 1,

		[Display(Name = "Aktif")]
		Active = 2,

		[Display(Name = "Pasif")]
		Inactive = 3,

		[Display(Name = "Kayıp")]
		Lost = 4,

	}
}
