using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AIMS.Models
{
    public class PaymentSetting
    {
        public int PaymentTypeId { get; set; }
        public int PaymentRateTypeId { get; set; }
        public string PaymentRateType { get; set; }
        public  double UnitPrice { get; set; }
        public double LectureHourPrice { get; set; }
        public double TutorHourPrice { get; set; }
        public double LabHourPrice { get; set; }

    }
}