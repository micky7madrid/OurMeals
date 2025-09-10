Public Class Form2

    Private shoppingList As ShoppingList
    Private ResetButtonVisibility As Boolean

    Public Sub New(shoppingListControl As ShoppingListControl)
        InitializeComponent()
        Me.shoppingList = shoppingListControl.GetShoppingList()
        Me.Text = Me.shoppingList.GetListName()
        Me.ShoppingListName.Text = Me.shoppingList.GetListName()
        PopulateDataGridView()
        Me.ResetButtonVisibility = Me.shoppingList.getIsCompleted()
        Me.ResetButton.Visible = ResetButtonVisibility

    End Sub
    Private Sub AddButton_Click(sender As Object, e As EventArgs) Handles AddButton.Click
        Dim newItemForm As New NewItemForm()

        If newItemForm.ShowDialog() = DialogResult.OK Then

            Dim newItem As New Item(newItemForm.itemName, newItemForm.quantity)

            shoppingList.AddItem(newItem)

            DataGridView1.Rows.Add(newItem.GetItemName(), newItem.GetQuantity(), False)

            NotificationView.AddNotification($"Item: {newItem.GetItemName()}, Quantity: {newItem.GetQuantity()} was added to: {shoppingList.GetListName()}.")
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        If e.ColumnIndex = DataGridView1.Columns("DeleteBut").Index Then
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo)
            If result = DialogResult.Yes Then

                Dim itemName As String = DataGridView1.Rows(e.RowIndex).Cells("ItemsCol").Value.ToString()

                DataGridView1.Rows.RemoveAt(e.RowIndex)
                shoppingList.RemoveItem(e.RowIndex)

                NotificationView.AddNotification($"Item: {itemName}, was removed from: {shoppingList.GetListName()}.")

            End If
        End If

        If e.ColumnIndex = DataGridView1.Columns("PurchasedCheckbox").Index Then
            DataGridView1.Rows(e.RowIndex).Cells("PurchasedCheckbox").Value = shoppingList.changeItemPurchasedStatus(e.RowIndex)
        End If

        If e.ColumnIndex = DataGridView1.Columns("EditBut").Index Then
            Dim editItemForm As New EditItemForm(shoppingList.GetItems()(e.RowIndex))

            If editItemForm.ShowDialog() = DialogResult.OK Then
                Dim item As Item = shoppingList.GetItems()(e.RowIndex)
                item.SetItemName(editItemForm.itemName)
                item.SetQuantity(editItemForm.quantity)
                item.SetPurchased(editItemForm.purchased)
                DataGridView1.Rows(e.RowIndex).Cells("ItemsCol").Value = item.GetItemName()
                DataGridView1.Rows(e.RowIndex).Cells("QuantityCol").Value = item.GetQuantity()
                DataGridView1.Rows(e.RowIndex).Cells("PurchasedCheckbox").Value = item.GetPurchased()

                NotificationView.AddNotification($"Modification in {shoppingList.GetListName()}; Item: {item.GetItemName()}, Quantity: {item.GetQuantity()}, Reaction: None.")
            End If

        End If

        If e.ColumnIndex = DataGridView1.Columns("AddToOtherList").Index Then
            Dim itemName As String = DataGridView1.Rows(e.RowIndex).Cells("ItemsCol").Value.ToString()
            Dim quantity As String = DataGridView1.Rows(e.RowIndex).Cells("QuantityCol").Value.ToString()
            AddItemFromRecipe.Show()
            AddItemFromRecipe.DefaultInputs(itemName, quantity)

            NotificationView.AddNotification($"Item: {itemName} was moved from {shoppingList.GetListName()}.")

        End If
    End Sub

    Private Sub PopulateDataGridView()
        DataGridView1.Rows.Clear()
        DataGridView1.Columns("EditBut").DefaultCellStyle.NullValue = "Click To Edit"
        DataGridView1.Columns("DeleteBut").DefaultCellStyle.NullValue = "Click To Delete"
        DataGridView1.Columns("AddToOtherList").DefaultCellStyle.NullValue = "Click To Add"

        Dim items = shoppingList.GetItems()

        For Each item As Item In items
            DataGridView1.Rows.Add(item.GetItemName(), item.GetQuantity(), item.GetPurchased())
        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub ChangeTitleBtn_Click(sender As Object, e As EventArgs) Handles ChangeTitleBtn.Click
        Dim userInput As String
        userInput = InputBox("Please enter what you would like to change the list title to:", "Change Title")

        If Not String.IsNullOrWhiteSpace(userInput) Then
            Dim oldTitle As String = shoppingList.GetListName
            shoppingList.SetListName(userInput)
            ShoppingListName.Text = shoppingList.GetListName

            Dim parentControl = Form1.shoppingListArr.Cast(Of ShoppingListControl).FirstOrDefault(Function(ctrl) ctrl.GetShoppingList Is shoppingList)
            If parentControl IsNot Nothing Then
                parentControl.UpdateTitle()
            End If

            NotificationView.AddNotification($"List name changed from: {oldTitle} to {userInput}.")
            MessageBox.Show($"The title of the shopping list is now {userInput}", "List Title Changed", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("List Title was not changed. Ensure non-blank input is given.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub ChangeDescriptionBtn_Click(sender As Object, e As EventArgs) Handles ChangeDescriptionBtn.Click
        Dim userInput As String
        userInput = InputBox("Please enter what you would like to change the list description to:", "Change Description")

        If Not String.IsNullOrWhiteSpace(userInput) Then
            shoppingList.changeDescription(userInput)

            Dim parentControl = CType(Form1.shoppingListArr.Cast(Of ShoppingListControl).FirstOrDefault(Function(ctrl) ctrl.GetShoppingList() Is shoppingList), ShoppingListControl)
            If parentControl IsNot Nothing Then
                parentControl.UpdateDescription()
            End If

            NotificationView.AddNotification($"{shoppingList.GetListName()} description was changed.")
            MessageBox.Show($"The description of the shopping list is now {userInput}", "List Description Changed", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("List Description was not changed. Ensure non-blank input is given.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub ChangeShopperBtn_Click(sender As Object, e As EventArgs) Handles ChangeShopperBtn.Click
        ChangeShopper.Show()
    End Sub

    Private Sub ConfirmButton_Click(sender As Object, e As EventArgs) Handles ConfirmButton.Click
        Dim itemArr = shoppingList.GetItems()
        Dim counter = 0

        For Each item As Item In itemArr
            If Not item.GetPurchased() Then
                counter = counter + 1
            End If
        Next

        If counter > 0 Then
            Dim result As DialogResult = MessageBox.Show(counter.ToString() + " item(s) are not marked as purchased. Do you still want to confirm the purchase?", "Confirm Purchase", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)
            If result = DialogResult.Cancel Then

            Else
                ShoppingListConfirmed()
            End If
        Else
            ShoppingListConfirmed()
        End If
    End Sub

    Private Sub ShoppingListConfirmed()
        Form1.ShoppingListSubsequentChanges(shoppingList)
        Form1.AddChangesToInventory(shoppingList)
        Form1.ChangeShoppingListGroupControlStatus(shoppingList, True)
        Me.shoppingList.setIsCompleted(True)
        Me.ResetButtonVisibility = True
        Me.ResetButton.Visible = True
        MessageBox.Show("Subsequent changes have been made to other non-routine shopping lists!")
        Me.Close()
    End Sub

    Private Sub ResetButton_Click(sender As Object, e As EventArgs) Handles ResetButton.Click
        'change the item prucahse bool to False
        For Each item As Item In shoppingList.GetItems()
            item.SetPurchased(False)
        Next

        'reflect the changes locally to the form since its already pre loaded
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                row.Cells("PurchasedCheckbox").Value = False
            End If
        Next

        Form1.ChangeShoppingListGroupControlStatus(shoppingList, False)
        Me.shoppingList.setIsCompleted(False)
        Me.ResetButtonVisibility = False
        Me.ResetButton.Visible = False
    End Sub

    Private Sub HomeButton_Click(sender As Object, e As EventArgs) Handles HomeButton.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub NotificationsButton_Click(sender As Object, e As EventArgs) Handles NotificationsButton.Click
        NotificationView.Show()
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FridgeView.Show()
        Me.Close()
    End Sub

    Private Sub SuppliesButton_Click(sender As Object, e As EventArgs) Handles SuppliesButton.Click
        FridgeForm.Show()
        Me.Close()
    End Sub

    Private Sub RecipesButton_Click(sender As Object, e As EventArgs) Handles RecipesButton.Click
        Recipes.Show()
        Me.Close()
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.ColumnHeadersDefaultCellStyle.Font = New Font(DataGridView1.Font, FontStyle.Bold)
        DataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub
End Class