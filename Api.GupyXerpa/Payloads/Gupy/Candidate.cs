namespace Api.GupyXerpa.Payloads.Gupy
{
    public class Candidate
    {
        public int id { get; set; }
        public string name { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string identificationDocument { get; set; }
        public string countryOfOrigin { get; set; }
        public string birthdate { get; set; }
        public string addressZipCode { get; set; }
        public string addressStreet { get; set; }
        public string addressNumber { get; set; }
        public string addressCity { get; set; }
        public string addressState { get; set; }
        public string addressStateShortName { get; set; }
        public string addressCountry { get; set; }
        public string addressCountryShortName { get; set; }
        public string mobileNumber { get; set; }
        public string phoneNumber { get; set; }
        public string schooling { get; set; }
        public string schoolingStatus { get; set; }
        public bool disabilities { get; set; }
        public string gender { get; set; }
    }


}
