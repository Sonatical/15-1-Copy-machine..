namespace CloneCustomer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Customer customer = null!;

        private void Form1_Load(object sender, EventArgs e)
        {
            customer = new("John", "Mendez", "jmendez@msysco.com");
            lblCustomer.Text = customer.GetDisplayText();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClone_Click(object sender, EventArgs e)
        {
            //Error message
            string errorMessage = Validator.IsInt32(txtCopies.Text, "Copies");
            if (string.IsNullOrEmpty(errorMessage))
            {
                //Make copies
                int count = Convert.ToInt16(txtCopies.Text);
                List<IDisplayable> copies = MakeCopiesForDisplay(customer, count);
                //Puts a copy into the copies display thingy
                lstCustomers.Items.Clear();
                foreach (IDisplayable copy in copies)
                {
                    lstCustomers.Items.Add(copy.GetDisplayText());
                }
            }
            else
            {
                MessageBox.Show(errorMessage, "Entry Error");
            }
        }
        //make copierer work and put it into the display for the world to see
        private List<IDisplayable> MakeCopiesForDisplay(ICloneable obj, int numCopies)
        {
            List<IDisplayable> list = new();

            for (int i = 0; i < numCopies; i++)
            {
                IDisplayable copy = (IDisplayable)obj.Clone();
                list.Add(copy);
            }

            return list;
        }
    }
}