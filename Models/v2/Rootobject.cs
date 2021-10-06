using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace MATORIN_Core_API.Models.v2
{
   
    public class Rootobject<T>
    {
        public T ResultData { get; set; }
    }

    public static class ErrMsg
    {
        public static readonly string Fail = "Fail";
        public static readonly string Success = "Success";

    }


    public abstract class ResultData
    {
        
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        protected ResultData(string errMsg, string errNo, string result)
        {
            ErrMsg = errMsg ;
            ErrNo = errNo;
            Result = result;
        }

       
    }
}
