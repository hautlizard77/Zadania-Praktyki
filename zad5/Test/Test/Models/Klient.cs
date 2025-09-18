using System.ComponentModel.DataAnnotations;

namespace Test.Models
{
    public class Klient
    {

        public int Id { get; set; }

        public string Name { get; set; }
        public string Surname { get; set; }

        [Required]
        public string PESEL { get; set; }

        public int BirthYear { get; set; }

        public int Gender { get; set; }

    }
}
