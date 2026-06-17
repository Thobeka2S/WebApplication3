using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace WebApplication3.Models
{
	public class package
	{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DisplayName("Package ID")]
        public int pack_ID { get; set; }
        [Required]
        [DisplayName("Package ID")]
        public string pack_name { get; set; }
    }
}
