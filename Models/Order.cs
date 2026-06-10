<<<<<<< HEAD
﻿namespace Peyk.Models
=======
<<<<<<< HEAD
﻿using System.ComponentModel.DataAnnotations;

namespace Peyk.Models
>>>>>>> af33b4f (replace project)
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int DriverId { get; set; }
        public int ParcelId { get; set; }
        public required Driver Driver { get; set; }
        public required  Customer Customer { get; set; }
        public required Parcel Parcel { get; set; }
        public required Location Reference { get; set; }
        public required Location Destination { get; set; }
        public long Rent { get; set; }
<<<<<<< HEAD
=======
        public Status Status { get; set; }
        [Timestamp]
        public required byte[] RowVersion { get; set; }
    }
    public enum Status{
        Pending ,
        Accepted ,
        InProgress , 
        Delivered ,
        Canceled
=======
﻿namespace Peyk.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int DriverId { get; set; }
        public int ParcelId { get; set; }
        public required Driver Driver { get; set; }
        public required  Customer Customer { get; set; }
        public required Parcel Parcel { get; set; }
        public required Location Reference { get; set; }
        public required Location Destination { get; set; }
        public long Rent { get; set; }
>>>>>>> 16cf41f (first commit)
>>>>>>> af33b4f (replace project)
    }
}
