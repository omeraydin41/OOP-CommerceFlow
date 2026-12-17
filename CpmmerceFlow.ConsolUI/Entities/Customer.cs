using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommerceFlow.ConsolUI.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = ""; //auto implemented property
        public string PhoneNumber { get; set; } = "";
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }//önemli alan kayıt aktıf mı pasifmi 
    }
}
