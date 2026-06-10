namespace Peyk.Models
{
    public class Parcel
    {
        public int ParcelId { get; set; }
<<<<<<< HEAD
=======
<<<<<<< HEAD
        public int? OrderId { get; set; }
=======
>>>>>>> 16cf41f (first commit)
>>>>>>> af33b4f (replace project)
        public required string Name { get; set; }
        public required string Explanation { get; set; }
        public double Weight { get; set; }
        public Order? Order { get; set; }
<<<<<<< HEAD
=======
<<<<<<< HEAD
        public byte[]? RowVersion { get; set; }
=======
>>>>>>> 16cf41f (first commit)
>>>>>>> af33b4f (replace project)
    }
}
