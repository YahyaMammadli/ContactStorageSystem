

namespace CContact
{
    class Contact
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }

        public override string ToString()
        {
            string favorite = IsFavorite ? "★" : " ";


            return $"{favorite} {Name} {Phone}";

        }
    }
}
