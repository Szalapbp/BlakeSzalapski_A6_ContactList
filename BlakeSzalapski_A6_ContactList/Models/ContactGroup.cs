using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlakeSzalapski_A6_ContactList.Models
{
    public class ContactGroup : List<Contact>
    {
        public string GroupName {  get; set; }
        public ContactGroup(string name, IEnumerable<Contact> contacts) : base(contacts)
        {
            GroupName = name;
        }
    }
}
