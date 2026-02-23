using BlakeSzalapski_A6_ContactList.Models;
using ContactModel = BlakeSzalapski_A6_ContactList.Models.Contact;


namespace BlakeSzalapski_A6_ContactList
{
    public partial class MainPage : ContentPage
    {
       
        public List<ContactGroup> GroupedContacts { get; set; }
        public MainPage()
        {
            InitializeComponent();
            LoadContacts();
            BindingContext = this;
        }

        private void LoadContacts()
        {
            var contacts = new List<ContactModel>
            {
                new ContactModel { Name="Abigail", Photo="pic2.png", Email="Abigail@mail.com", Phone="111-222-1234", Description="Fiance" },
                new ContactModel{Name="Brett", Photo="pic1.png", Email="Brett@mail.com", Phone="222-333-5432", Description="Friend"},
                new ContactModel{Name="Ian", Photo="pic1.png", Email="Ian@mail.com", Phone="333-333-5432", Description="Friend"},
                new ContactModel{Name="Audrey", Photo="pic2.png", Email="Audrey@mail.com", Phone="222-443-5452", Description="Sister"},
                new ContactModel{Name="Mom", Photo="pic2.png", Email="Mom@mail.com", Phone="453-323-2432", Description="Mom"},
                new ContactModel{Name="Dad", Photo="pic1.png", Email="Dad@mail.com", Phone="123-332-5477", Description="Dad"},
                new ContactModel{Name="Jerry", Photo="pic3.png", Email="Jerry@mail.com", Phone="252-399-5222", Description="Guy from school"},
                new ContactModel{Name="Larry", Photo="pic3.png", Email="Larry@mail.com", Phone="444-343-5442", Description="Evil Larry"},
                new ContactModel{Name="Nate", Photo="pic1.png", Email="Nate@mail.com", Phone="992-333-5992", Description="Guy from work"},
                new ContactModel{Name="Riley", Photo="pic4.png", Email="Riley@mail.com", Phone="662-363-5892", Description="Abbey's friend"},
                new ContactModel{Name="Brooke", Photo="pic4.png", Email="Brooke@mail.com", Phone="212-311-1112", Description="Abbey's other friend"},
                new ContactModel{Name="Jack", Photo="pic1.png", Email="Jack@mail.com", Phone="202-003-5000", Description="Friend from school"},
                new ContactModel{Name="Jacob", Photo="pic1.png", Email="Jacob@mail.com", Phone="222-953-5952", Description="Friend from work"},
                new ContactModel{Name="Travis", Photo="pic3.png", Email="Travis@mail.com", Phone="122-000-5432", Description="Financial Advisor"},
                new ContactModel{Name="Gary", Photo="pic1.png", Email="Gary@mail.com", Phone="992-339-9032", Description="Lawyer"}

            };

            GroupedContacts=contacts.GroupBy(c => c.Name[0].ToString()).OrderBy(g=>g.Key).Select(g=> new ContactGroup(g.Key, g)).ToList();
        }

        private async void OnContactSelected(object sender, SelectionChangedEventArgs e)
        {
            if(e.CurrentSelection.FirstOrDefault() is ContactModel selected)
            {
                await Navigation.PushAsync(new ContactDetails(selected));
                ContactsCollection.SelectedItem = null;
            }
        }

        
    }

}
