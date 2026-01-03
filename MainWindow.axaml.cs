using System;
using Avalonia.Controls;
using Avalonia.Media;
using CADability;
using CADability.UserInterface;

namespace AvaloniaCadMenu;

public partial class MainWindow : Window, ICommandHandler
{
    public MainWindow()
    {
        InitializeComponent();

        Border? sidePanel = null!;
        TextBlock mainArea = null!;


        var menu = new Menu();
        var dockPanel = new DockPanel();
        dockPanel.LastChildFill = true;

        DockPanel.SetDock(menu, Dock.Top);
        dockPanel.Children.Add(menu);
        var mainMenu = MenuResource.LoadMenuDefinition("SDI Menu", true, this);
        if (mainMenu != null)
        {
            foreach (var mwh in mainMenu)
            {
                var item = ConvertToMenuItem(mwh);
                menu.Items.Add(item);
            }
        }
        var grid = new Avalonia.Controls.Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });

        mainArea = new TextBlock
        {
            Text = "Main Window Area",
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
        };
        Avalonia.Controls.Grid.SetColumn(mainArea, 0);

        sidePanel = new Border
        {
            Background = Brushes.LightGray,
            Child = new TextBlock
            {
                Text = "Side Panel"
            }
        };

        Avalonia.Controls.Grid.SetColumn(sidePanel, 1);

        grid.Children.Add(mainArea);
        grid.Children.Add(sidePanel);

        dockPanel.Children.Add(grid);



        Content = dockPanel;
    }

    public bool OnCommand(string menuId)
    {
        Console.WriteLine($"Menu clicked: {menuId}");
        return true;
    }

    public void OnSelected(MenuWithHandler selectedMenu, bool selected)
    {
        throw new System.NotImplementedException();
    }

    public bool OnUpdateCommand(string menuId, CommandState commandState)
    {
        throw new System.NotImplementedException();
    }

    Control ConvertToMenuItem(MenuWithHandler mwh)
    {
        if (mwh.Text == "-") return new Separator();

        var item = new MenuItem { Header = mwh.Text };
        item.Click += (s, e) => mwh.Target.OnCommand(mwh.ID);

        if (mwh.SubMenus != null)
        {
            foreach (var sub in mwh.SubMenus)
                item.Items.Add(ConvertToMenuItem(sub));
        }

        return item;
    }
}