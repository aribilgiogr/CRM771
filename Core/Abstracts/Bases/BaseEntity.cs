using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Abstracts.Base
{
	public class BaseEntity
	{
		[Key] // Guid Format: ABCD1234-5678-90AB-CDEF-1234567890AB
		public string Id { get; set; } = Guid.NewGuid().ToString();
		public DateTime CreatedAt { get; set; } = DateTime.Now;
		public DateTime? UpdatedAt { get; set; }
	}
}
