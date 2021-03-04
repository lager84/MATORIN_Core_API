using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_news_feed_Result
    {
        [Key]
        public int ID { get; set; }
        public string NAME { get; set; }
        public string PREVIEW_TEXT { get; set; }
        public string PREVIEW_PICTURE { get; set; }
        public string PREVIEW_TEXT_TYPE { get; set; }
        public int? DATE_CREATE { get; set; }
        public int? PROJECT_ID { get; set; }
        public string FILES { get; set; }
        public bool? IS_IMPORTANT { get; set; }
        public bool? TOP_ATTACHED { get; set; }
        public string FILE_NAME { get; set; }
        public string AUTHOR { get; set; }
        public string IN100GRAM { get; set; }
    }

    public class sp_QUICK_API_get_news_feed_params
    {
        [Required]
        public string tokenID { get; set; }
    }

    public class Rootobject_get_news_feed
    {
        public ResultData_get_news_feed ResultData { get; set; }

    }

    public class ResultData_get_news_feed
    {
        public Resultdata_get_news_feed[] NEWS { get; set; }
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string IN100GRAM { get; set; }
        public string Result { get; set; }
    }

    public class Resultdata_get_news_feed
    {
        
        public string ID { get; set; }
        public string NAME { get; set; }
        public string PREVIEW_TEXT { get; set; }
        public string PREVIEW_PICTURE { get; set; }
        public string PREVIEW_TEXT_TYPE { get; set; }
        public string DATE_CREATE { get; set; }
        public string FILES { get; set; }
        public string IS_IMPORTANT { get; set; }
        public string TOP_ATTACHED { get; set; }
        public string FILE_NAME { get; set; }
        public string AUTHOR { get; set; }
    }
}