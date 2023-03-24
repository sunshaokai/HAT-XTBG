using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LeaRun.WebApp.Areas.PMC.Models
{
    /// <summary>
    /// 身份证输出对象
    /// </summary>
    [DataContract]
    public class TestResponse
    {
        [DataMember(Name = "log_id")]
        public string Log_Id { get; set; }

        [DataMember(Name = "direction")]
        public string Direction { get; set; }

        [DataMember(Name = "words_result_num")]
        public int Words_Result_Num { get; set; }

        [DataMember(Name = "words_result")]
        public List<Words_Result> Words_Result { get; set; }
    }
    /*
    {
  "log_id": 1701876804331982383,
  "direction": 0,
  "words_result_num": 1,
  "words_result": [
    {
      "words": "1234",
      "probability": {
        "variance": 5E-06,
        "average": 0.998376,
        "min": 0.994462
      }
    }
  ]
}
        */
    public class Words_Result
    {
        [DataMember(Name = "words")]
        public string Words { get; set; }
        [DataMember(Name = "probability")]
        public Probability Probability { get; set; }
    }
    public class Probability
    {
        [DataMember(Name = "words")]
        public string variance { get; set; }
        [DataMember(Name = "average")]
        public string Average { get; set; }
        [DataMember(Name = "min")]
        public string Min { get; set; }

    }
}
