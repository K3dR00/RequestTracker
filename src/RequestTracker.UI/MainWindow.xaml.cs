using System.Collections.ObjectModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using RequestTracker.Models;
using RequestTracker.UI.Services;

namespace RequestTracker.UI;

public partial class MainWindow : Window
{
    private readonly ApiClient _api;
    private readonly ObservableCollection<UserRequest> _requests = new();

    public MainWindow()
    {
        InitializeComponent();

        _api = new ApiClient(new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5000/")
        });

        RequestGrid.ItemsSource = _requests;

        PriorityCombo.ItemsSource = new[] { "Low", "Medium", "High", "Critical" };
        PriorityCombo.SelectedIndex = 1;

        StatusCombo.ItemsSource = Enum.GetValues(typeof(RequestStatus));
        StatusCombo.SelectedIndex = 0;

        Loaded += async (_, _) => await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        try
        {
            var list = await _api.GetRequestsAsync();
            _requests.Clear();
            foreach (var r in list) _requests.Add(r);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось загрузить заявки: {ex.Message}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RequestGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (RequestGrid.SelectedItem is UserRequest r)
        {
            TitleBox.Text = r.Title;
            DescriptionBox.Text = r.Description;
            AuthorBox.Text = r.AuthorName;
            PriorityCombo.SelectedItem = r.Priority;
            StatusCombo.SelectedItem = r.Status;
        }
    }

    private async void AddButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleBox.Text))
        {
            MessageBox.Show("Введите тему заявки");
            return;
        }

        try
        {
            await _api.CreateAsync(new RequestCreateDto
            {
                Title = TitleBox.Text,
                Description = DescriptionBox.Text,
                AuthorName = string.IsNullOrWhiteSpace(AuthorBox.Text) ? "Аноним" : AuthorBox.Text,
                Priority = PriorityCombo.SelectedItem as string ?? "Medium"
            });

            TitleBox.Clear();
            DescriptionBox.Clear();
            AuthorBox.Clear();
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка создания: {ex.Message}");
        }
    }

    private async void UpdateButton_Click(object sender, RoutedEventArgs e)
    {
        if (RequestGrid.SelectedItem is not UserRequest r)
        {
            MessageBox.Show("Выберите заявку в таблице");
            return;
        }

        try
        {
            await _api.UpdateAsync(r.Id, new RequestUpdateDto
            {
                Title = TitleBox.Text,
                Description = DescriptionBox.Text,
                Priority = PriorityCombo.SelectedItem as string ?? "Medium"
            });
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка обновления: {ex.Message}");
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (RequestGrid.SelectedItem is not UserRequest r)
        {
            MessageBox.Show("Выберите заявку в таблице");
            return;
        }

        if (MessageBox.Show($"Удалить заявку «{r.Title}»?",
                "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            await _api.DeleteAsync(r.Id);
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка удаления: {ex.Message}");
        }
    }

    private async void ChangeStatusButton_Click(object sender, RoutedEventArgs e)
    {
        if (RequestGrid.SelectedItem is not UserRequest r)
        {
            MessageBox.Show("Выберите заявку в таблице");
            return;
        }

        if (StatusCombo.SelectedItem is not RequestStatus status) return;

        try
        {
            await _api.ChangeStatusAsync(r.Id, status);
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка смены статуса: {ex.Message}");
        }
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        => await RefreshAsync();
}
