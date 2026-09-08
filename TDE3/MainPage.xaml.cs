namespace TDE3;

public partial class MainPage : ContentPage
{
    private List<CheckBox> checkBoxes = new();

    public MainPage()
    {
        InitializeComponent();
    }

    private void AdicionarTarefa_Clicked(object sender, EventArgs e)
    {
        string tarefa = TarefaEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(tarefa))
            return;

        CheckBox checkBox = new CheckBox
        {
            VerticalOptions = LayoutOptions.Center,
             Color = Colors.Green,
        };

        Label label = new Label
        {
            Text = tarefa,
            FontSize = 18,
            VerticalOptions = LayoutOptions.Center,
            TextColor = Colors.Black
        };

        checkBox.CheckedChanged += (s, args) =>
        {
            if (args.Value)
            {
                label.TextDecorations = TextDecorations.Strikethrough;
                label.TextColor = Colors.Grey;
            }
            else
            {
                label.TextDecorations = TextDecorations.None;
                label.TextColor = Colors.Black;
            }

            AtualizarContador();
        };

        checkBoxes.Add(checkBox);

        HorizontalStackLayout tarefaLayout = new HorizontalStackLayout
        {
            Spacing = 10
        };

        tarefaLayout.Children.Add(checkBox);
        tarefaLayout.Children.Add(label);

        ListaTarefas.Children.Add(tarefaLayout);

        TarefaEntry.Text = "";

        AtualizarContador();
    }

    private void AtualizarContador()
    {
        int total = checkBoxes.Count;
        int concluidas = checkBoxes.Count(c => c.IsChecked);

        ContadorLabel.Text =
            $"{concluidas} de {total} tarefas concluídas";
    }
}
