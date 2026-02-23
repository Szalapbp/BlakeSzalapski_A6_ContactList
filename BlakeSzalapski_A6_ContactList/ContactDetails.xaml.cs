using System.Xml;
using ContactModel = BlakeSzalapski_A6_ContactList.Models.Contact;


namespace BlakeSzalapski_A6_ContactList;

public partial class ContactDetails : ContentPage
{
    public ContactDetails(ContactModel contact)
    {
        InitializeComponent();

        PhotoImage.Source = contact.Photo;
        NameLabel.Text = contact.Name;
        EmailLabel.Text = "Email: " + contact.Email;
        PhoneLabel.Text = "Phone: " + contact.Phone;
        DescriptionLabel.Text = contact.Description;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
