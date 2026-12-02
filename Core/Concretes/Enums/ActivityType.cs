using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.Enums
{
	public enum ActivityType
	{
		[Display(Name = "Telefon Araması")]
		Call = 1,

		[Display(Name = "E-posta Gönderme")]
		Email = 2,

		[Display(Name = "Toplantı")]
		Meeting = 3,

		[Display(Name = "Görev")]
		Task = 4,

		[Display(Name = "Not")]
		Note = 5,

		[Display(Name = "Demo")]
		Demo = 6,

		[Display(Name = "Takip Araması")]
		FollowUpCall = 7,


	}
}
