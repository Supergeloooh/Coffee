using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coffee_Machine_DAL.Coffee
{
    [Table("Coffee")]
    public class Coffee
    {

        [Key]
        [Column("id")]
        public int ID { get; set; }

    }
}
