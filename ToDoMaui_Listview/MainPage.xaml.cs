namespace ToDoMaui_Listview;

using System.Collections.ObjectModel;

public partial class MainPage : ContentPage
{
    // Holds our list of to-do items and updates the UI automatically when changed
    ObservableCollection<ToDoClass> todoItems = new ObservableCollection<ToDoClass>();
    
    // Variables to track unique IDs and the current item being edited
    int nextId = 1;
    ToDoClass? currentEditingItem = null;

    public MainPage()
    {
        InitializeComponent();
        
        // Bind the ListView to our ObservableCollection
        todoLV.ItemsSource = todoItems;
    }

    private void AddToDoItem(object sender, EventArgs e)
    {
        // Validation: Prevent empty entries
        if (string.IsNullOrWhiteSpace(titleEntry.Text) || string.IsNullOrWhiteSpace(detailsEditor.Text))
        {
            DisplayAlert("Error", "Please enter both a title and details.", "OK");
            return;
        }

        // Create new item
        var newItem = new ToDoClass
        {
            id = nextId++,
            title = titleEntry.Text,
            detail = detailsEditor.Text
        };

        // Add to the list
        todoItems.Add(newItem);
        
        // Clear fields after adding
        ClearInputFields();
    }

    private void EditToDoItem(object sender, EventArgs e)
    {
        if (currentEditingItem == null) return;

        if (string.IsNullOrWhiteSpace(titleEntry.Text) || string.IsNullOrWhiteSpace(detailsEditor.Text))
        {
            DisplayAlert("Error", "Please enter both a title and details.", "OK");
            return;
        }

        // Update the existing item
        currentEditingItem.title = titleEntry.Text;
        currentEditingItem.detail = detailsEditor.Text;

        // Reset the UI using the cancel method logic
        CancelEdit(sender, e); 
    }

    private void CancelEdit(object sender, EventArgs e)
    {
        ClearInputFields();
        currentEditingItem = null;
        
        // Reset button visibilities back to default
        addBtn.IsVisible = true;
        editBtn.IsVisible = false;
        cancelBtn.IsVisible = false;
    }

    private void DeleteToDoItem(object sender, EventArgs e)
    {
        // Extract the ID from the button's ClassId property
        var button = sender as Button;
        if (button != null && int.TryParse(button.ClassId, out int idToDelete))
        {
            // Find the item with the matching ID
            var itemToRemove = todoItems.FirstOrDefault(t => t.id == idToDelete);
            
            if (itemToRemove != null)
            {
                todoItems.Remove(itemToRemove);

                // If the user happens to delete the item they are currently editing, reset the edit state
                if (currentEditingItem != null && currentEditingItem.id == idToDelete)
                {
                    CancelEdit(sender, e);
                }
            }
        }
    }

    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        // Cast the tapped item to our ToDoClass
        if (e.Item is ToDoClass tappedItem)
        {
            currentEditingItem = tappedItem;
            
            // Populate the text fields with the tapped item's data
            titleEntry.Text = tappedItem.title;
            detailsEditor.Text = tappedItem.detail;

            // Show the edit/cancel buttons, hide the add button
            addBtn.IsVisible = false;
            editBtn.IsVisible = true;
            cancelBtn.IsVisible = true;
        }
    }

    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        // Deselect the item immediately so it doesn't stay highlighted in gray
        if (e.SelectedItem != null)
        {
            todoLV.SelectedItem = null;
        }
    }

    private void ClearInputFields()
    {
        titleEntry.Text = string.Empty;
        detailsEditor.Text = string.Empty;
    }
}