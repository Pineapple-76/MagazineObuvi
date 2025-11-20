using System;

namespace ShoeStoreManagement.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public string OrderCode { get; set; }
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public int PickupPointID { get; set; }
        public string PickupAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int UserID { get; set; }
        public string CustomerName { get; set; }
        public string PickupCode { get; set; }
    }
}