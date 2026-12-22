using System.Windows.Forms;

public class BaseForm : Form
{
    public static new Form ActiveForm { set; get; }


    public BaseForm()
    {
        Momento.Main.FormManager.RegisterForm(this);
    }

    ~BaseForm()
    {
        Momento.Main.FormManager.DeregisterForm(this);
    }
}
