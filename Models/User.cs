<<<<<<< HEAD
﻿namespace Peyk.Models
{
    public class User
    {
=======
<<<<<<< HEAD
﻿using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Peyk.Models
{
    public class User
    {
        [Key]
=======
﻿namespace Peyk.Models
{
    public class User
    {
>>>>>>> 16cf41f (first commit)
>>>>>>> af33b4f (replace project)
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Mobile { get; set; }
<<<<<<< HEAD
        public string Password { get; set; }
        public required string Role { get; set; }
=======
<<<<<<< HEAD
        public required string Password { get; set; }
        public required string Role { get; set; }
        [AllowNull]
        public string? JwtSecret { get; set; }
        public Driver? Driver { get; set; }
        public Customer? Customer { get; set; }
        [Timestamp]
        public byte[]? RowVersion { get; set; }
=======
        public string Password { get; set; }
        public required string Role { get; set; }
>>>>>>> 16cf41f (first commit)
>>>>>>> af33b4f (replace project)
    }
}
