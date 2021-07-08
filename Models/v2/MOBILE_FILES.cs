using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class MOBILE_FILES
    {
       [Key]
      public long id { get; set; }
      public string tokenID {get; set;}
      public string sign {get; set;}
      public string url {get; set;}
      public string datestamp {get; set;}

    }

    public class UploadFile_param
    {
     
        public string tokenID { get; set; }
     
        public string sign { get; set; }

        public IFormFile uploadedFile { get; set;}
    }

    public class Rootobject_ResponseUploadFile
    {
        public ResponseUploadFile ResultData { get; set; }
    }

    public class ResponseUploadFile
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public string URL { get; set; }
        public string URL_Prev { get; set; }
    }

}