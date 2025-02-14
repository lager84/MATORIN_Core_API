using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MATORIN_Core_API.Models.v2
{
    public class Rootobject_Get_Comments_Img_for_Raport
    {
        public string result { get; set; }
        public string[] imgArr { get; set; }
        public string[] imgArrDone { get; set; }
    }

   

    public class Get_Comments_Img_for_Raport_param
    {
        public int rid { get; set; }
        public string req_guid { get; set; }
    }
}
