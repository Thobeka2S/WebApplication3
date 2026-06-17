using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace WebApplication3.Models
{
	public class subscriber
	{
        [Key]

        [DisplayName("Subscriber ID")]
        [MinLength(13), MaxLength(13)]
        public string sub_ID { get; set; }

        [Required]
        [DisplayName("Subscriber Name")]
        [StringLength(50)]
        public string sub_name { get; set; }

        [Required]
        [DisplayName("Subscriber Email")]
        [EmailAddress]
        public string sub_email { get; set; }

        [Required]
        [DisplayName("Months Subscribed")]
        [Range(1, int.MaxValue)]
        public int sub_month { get; set; }

        [Required]
        [DisplayName("Months Subscribed")]
        public double sub_fee { get; set; }

        // FK
        public package packages { get; set; }
        public virtual int pack_ID { get; set; }

        public string getcalcsubfee()
        {
            NRDbContext db = new NRDbContext();
            var subpack = (from d in db.packages
                           where d.pack_ID == pack_ID
                           select d.pack_name)
                           .Single();

            return subpack;
        }
        public double calcsubfee()
        {
            double fee = 0;
            if (getcalcsubfee() == "standard")
            {
                fee = sub_month * 80;
            }
            else if (getcalcsubfee() == "premium")
            {
                fee = sub_month * 150;
            }
            return fee;
        }
    }
}