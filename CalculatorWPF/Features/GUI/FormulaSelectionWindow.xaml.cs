namespace System.Windows.Calculator
{
    using System.Reflection;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;

    /// <summary>
    /// Interaktionslogik für FormulaSelectionWindow.xaml
    /// </summary>
    public partial class FormulaSelectionWindow : WindowBase
    {
        public FormulaSelectionWindow()
        {
            this.InitializeComponent();
            WeakEventManager<WindowBase, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);
        }

        public List<FormulaItem> Items { get; private set; }

        public FormulaItem SelectedItem
        {
            get => base.GetValue<FormulaItem>();
            set => base.SetValue(value);
        }

        private static FormulaItem GetFormulaItem(Type type)
        {
            FormulaAttribute attribute = type.GetCustomAttribute<FormulaAttribute>();

            if (attribute == null)
                return null;

            return new FormulaItem
            {
                Category = attribute.Category,
                Name = attribute.Name,
                Signature = attribute.Signature,
                InsertText = attribute.InsertText,
                Example = attribute.Example,
                Description = attribute.Description
            };
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {

            this.Items = GetFormulaDescriptionData().OrderBy(item => item.Category).ToList(); 

            // Konstanten
            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "PI",
                InsertText = "PI",
                Signature = "Number",
                Description = "Kreiszahl PI"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "E",
                InsertText = "E",
                Signature = "Number",
                Description = "Eulersche Zahl"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "π",
                InsertText = "π",
                Signature = "Number",
                Description = "Kreiszahl π"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "MWST",
                InsertText = "MWST",
                Signature = "Number",
                Description = "Mehrwertsteuer 19%"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "LEDrot",
                InsertText = "LEDrot",
                Signature = "Number",
                Description = "Verlustleistung LED Rot",
                Example = "LED Rot 2.0V"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "LEDgelb",
                InsertText = "LEDgelb",
                Signature = "Number",
                Description = "LED Gelb",
                Example = "LED Gelb 2.0V"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "LEDgruen",
                InsertText = "LEDgruen",
                Signature = "Number",
                Description = "LED Grün",
                Example = "LED Grün 2.2V"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "LEDblau",
                InsertText = "LEDblau",
                Signature = "Number",
                Description = "LED Blau",
                Example = "LED Blau 3.2V"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "LEDhell",
                InsertText = "LEDhell",
                Signature = "Number",
                Description = "LED Helligkeit; hell",
                Example = "LED Hell 20mA"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "LEDmittel",
                InsertText = "LEDmittel",
                Signature = "Number",
                Description = "LED Helligkeit; mittel",
                Example = "LED Mittel 10mA"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "LEDdunkel",
                InsertText = "LEDdunkel",
                Signature = "Number",
                Description = "LED Helligkeit; dunkel",
                Example = "LED Dunkel 2mA"
            });

            Items.Add(new FormulaItem()
            {
                Category = "Konstante",
                Name = "M",
                InsertText = "M"
            });

            this.DataContext = this;

            await Dispatcher.InvokeAsync(() =>
            {
                this.lvItems.SelectedIndex = 0;

                var firstItem = this.lvItems.ItemContainerGenerator.ContainerFromIndex(this.lvItems.SelectedIndex) as ListViewItem;
                if (firstItem != null)
                {
                    firstItem.Focus();
                    Keyboard.Focus(firstItem);
                }
            }, System.Windows.Threading.DispatcherPriority.Background);

        }

        private List<FormulaItem> GetFormulaDescriptionData()
        {
            List<FormulaItem> items = new List<FormulaItem>();
            Assembly assembly = typeof(ICalculatorFunction).Assembly;

            foreach (Type type in assembly.GetTypes())
            {
                if (typeof(ICalculatorFunction).IsAssignableFrom(type) == false)
                {
                    continue;
                }

                FormulaItem item = GetFormulaItem(type);

                if (item != null)
                {
                    items.Add(item);
                }
            }

            return items;
        }


        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                DialogResult = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                DialogResult = false;
                return;
            }

            base.OnPreviewKeyDown(e);
        }

        private void lvItems_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DialogResult = true;
        }
    }
}
