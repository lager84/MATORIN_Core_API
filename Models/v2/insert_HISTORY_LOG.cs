using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class insert_HISTORY_LOG
    {
        [Key]
        public string LogType { get; set; }
    }

    public class Rootobject_New_prof_comment_request_add
    {
        public Resultdata_New_prof_comment_request_add ResultData { get; set; }
    }

    public class Resultdata_New_prof_comment_request_add
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string ID { get; set; }
        public string Result { get; set; }
    }

  public class Params_Rootobject_New_prof_comment_request_add
    {
      public string AUTHOR { get; set; }

      public string Comment { get; set; }

      public string lg { get; set; }

      public string path { get; set; }

       public string  rq { get; set; }
        public string REQ_GUID { get; set; }

    }

}