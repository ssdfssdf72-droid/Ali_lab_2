namespace WpfApp.Model
{
    public class Person
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public System.DateTime Birthday { get; set; }

        public Person ShallowCopy() => (Person)this.MemberwiseClone();

        public Person CopyFromPersonDPO(PersonDpo dpo)
        {
            this.Id = dpo.Id;
            this.FirstName = dpo.FirstName;
            this.LastName = dpo.LastName;
            this.Birthday = dpo.Birthday;
            return this;
        }
    }
}
