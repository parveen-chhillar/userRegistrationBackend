namespace UserRegistrationAPI.DTOs
{
    public class UserDto
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Dob { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Phone { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public List<string> Hobbies { get; set; }
        public string PhotoPath { get;set; }
        public bool Agree { get; set; }
    }

    public class UserFormDto
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Dob { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Phone { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public List<string> Hobbies { get; set; }
        public bool Agree { get; set; }

        // File upload
        public IFormFile? Photo { get; set; }
    }

}
