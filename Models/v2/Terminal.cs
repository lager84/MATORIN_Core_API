using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MATORIN_Core_API.Models.v2
{
    public class Params_terminal
    {
        [Required]
        public string tun_id { get; set; }
        [Required]
        public string action { get; set; }
        public bool test { get; set; }

    }
}
