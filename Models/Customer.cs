<<<<<<< HEAD
﻿namespace Peyk.Models
=======
<<<<<<< HEAD
﻿using System.ComponentModel.DataAnnotations;

namespace Peyk.Models
>>>>>>> af33b4f (replace project)
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
<<<<<<< HEAD
=======
        public required User User { get; set; }
        public ICollection<Order>? Orders { get; set; }
        public byte[]? RowVersion { get; set; }
=======
﻿namespace Peyk.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
>>>>>>> 16cf41f (first commit)
>>>>>>> af33b4f (replace project)
    }
}
