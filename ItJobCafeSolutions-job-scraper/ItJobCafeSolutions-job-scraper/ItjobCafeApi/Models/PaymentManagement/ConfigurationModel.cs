using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models.PaymentManagement
{
    public class ConfirmationModel
    {
        public string TransactionId { get; set; }
        public string Reason { get; set; }

        public string Price { get; set; }

        public int Status { get; set; }
    }
}