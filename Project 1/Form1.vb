Public Class Form1

    Dim arrCounty() As String
    Dim arrState() As String
    Dim arrIncome() As Integer
    Dim arrHousehold() As Integer

    Dim intIndex As Integer

    'Load Form
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnTotalHouseholdsSurveyed.Enabled = False
        btnAverageHouseholdIncome.Enabled = False
        btnPercentHouseholdsInPoverty.Enabled = False
    End Sub

    ' Submit Button
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim strLocation As String
        Dim intIncome As Integer
        Dim intHousehold As Integer
        Dim blnValidated As Boolean = True

        Get_Validate_Input(strLocation, intIncome, intHousehold, blnValidated)

        If blnValidated Then
            Load_Data_Into_Arrays(strLocation, intIncome, intHousehold)
            btnTotalHouseholdsSurveyed.Enabled = True
            btnAverageHouseholdIncome.Enabled = True
            btnPercentHouseholdsInPoverty.Enabled = True
        End If
    End Sub

    ' Input validation
    Private Sub Get_Validate_Input(ByRef strLocation As String, ByRef intIncome As Integer, ByRef intHousehold As Integer, ByRef blnValidated As Boolean)
        Get_Validate_Location(strLocation, blnValidated)
        If blnValidated Then Get_Validate_Income(intIncome, blnValidated)
        If blnValidated Then Get_Validate_Household(intHousehold, blnValidated)
    End Sub

    Private Sub Get_Validate_Location(ByRef strLocation As String, ByRef blnValidated As Boolean)
        If cboCountyAndState.Text = "" Then
            MessageBox.Show("County and State is required")
            blnValidated = False
            cboCountyAndState.Focus()
        Else
            strLocation = cboCountyAndState.Text
        End If
    End Sub

    Private Sub Get_Validate_Income(ByRef intIncome As Integer, ByRef blnValidated As Boolean)
        If Integer.TryParse(txtHouseholdIncome.Text, intIncome) Then
            If intIncome <= 0 Then
                MessageBox.Show("Income must be greater than 0")
                blnValidated = False
                txtHouseholdIncome.Focus()
            End If
        Else
            MessageBox.Show("Please enter a valid numeric income")
            blnValidated = False
            txtHouseholdIncome.Focus()
        End If
    End Sub

    Private Sub Get_Validate_Household(ByRef intHousehold As Integer, ByRef blnValidated As Boolean)
        If Integer.TryParse(txtNumberInHousehold.Text, intHousehold) Then
            If intHousehold <= 0 Then
                MessageBox.Show("Household must be greater than 0")
                blnValidated = False
                txtNumberInHousehold.Focus()
            End If
        Else
            MessageBox.Show("Please enter a valid numeric household value")
            blnValidated = False
            txtNumberInHousehold.Focus()
        End If
    End Sub

    ' Load data into arrays
    Private Sub Load_Data_Into_Arrays(ByVal strLocation As String, ByVal intIncome As Integer, ByVal intHousehold As Integer)
        ReDim Preserve arrCounty(intIndex)
        ReDim Preserve arrState(intIndex)
        ReDim Preserve arrIncome(intIndex)
        ReDim Preserve arrHousehold(intIndex)

        Select Case strLocation
            Case "Hamilton, Ohio"
                arrCounty(intIndex) = "Hamilton"
                arrState(intIndex) = "Ohio"
            Case "Butler, Ohio"
                arrCounty(intIndex) = "Butler"
                arrState(intIndex) = "Ohio"
            Case "Boone, Kentucky"
                arrCounty(intIndex) = "Boone"
                arrState(intIndex) = "Kentucky"
            Case "Kenton, Kentucky"
                arrCounty(intIndex) = "Kenton"
                arrState(intIndex) = "Kentucky"
        End Select

        arrIncome(intIndex) = intIncome
        arrHousehold(intIndex) = intHousehold

        intIndex += 1

        cboCountyAndState.SelectedIndex = -1
        txtHouseholdIncome.Clear()
        txtNumberInHousehold.Clear()
        cboCountyAndState.Focus()
    End Sub

    ' Total Households 
    Private Function CalculateTotalHouseholds(ByVal countyName As String) As Integer
        Dim count As Integer = 0
        For i As Integer = 0 To arrCounty.Length - 1
            If arrCounty(i) = countyName Then
                count += 1
            End If
        Next
        Return count
    End Function

    ' Average Income 
    Private Function CalculateAverageIncome(ByVal countyName As String) As Double
        Dim total As Integer = 0
        Dim count As Integer = 0
        For i As Integer = 0 To arrCounty.Length - 1
            If arrCounty(i) = countyName Then
                total += arrIncome(i)
                count += 1
            End If
        Next
        If count > 0 Then
            Return total / count
        Else
            Return 0
        End If
    End Function

    ' Poverty % 
    Private Function CalculatePovertyPercent(ByVal countyName As String) As Double
        Dim poorCount As Integer = 0
        Dim total As Integer = 0
        For i As Integer = 0 To arrCounty.Length - 1
            If arrCounty(i) = countyName Then
                total += 1
                Dim blnPoor As Boolean = False
                Dim income = arrIncome(i)
                Dim house = arrHousehold(i)
                If (house = 2 Or house = 3) And income < 10000 Then
                    blnPoor = True
                End If
                If (house = 4 Or house = 5) And income < 25000 Then
                    blnPoor = True
                End If
                If house > 5 And income < 35000 Then
                    blnPoor = True
                End If
                If blnPoor Then
                    poorCount += 1
                End If
            End If
        Next
        If total > 0 Then
            Return (poorCount / total) * 100
        Else
            Return 0
        End If
    End Function

    ' Button Events 
    Private Sub btnTotalHouseholdsSurveyed_Click(sender As Object, e As EventArgs) Handles btnTotalHouseholdsSurveyed.Click
        lstResults.Items.Clear()
        lstResults.Items.Add("Total Households Surveyed")
        lstResults.Items.Add("")
        lstResults.Items.Add("Ohio:")
        lstResults.Items.Add("   Hamilton: " & CalculateTotalHouseholds("Hamilton"))
        lstResults.Items.Add("   Butler: " & CalculateTotalHouseholds("Butler"))
        lstResults.Items.Add("Kentucky:")
        lstResults.Items.Add("   Boone: " & CalculateTotalHouseholds("Boone"))
        lstResults.Items.Add("   Kenton: " & CalculateTotalHouseholds("Kenton"))
    End Sub

    Private Sub btnAverageHouseholdIncome_Click(sender As Object, e As EventArgs) Handles btnAverageHouseholdIncome.Click
        lstResults.Items.Clear()
        lstResults.Items.Add("Average Household Income")
        lstResults.Items.Add("")
        lstResults.Items.Add("Ohio:")
        lstResults.Items.Add("   Hamilton: $" & CalculateAverageIncome("Hamilton").ToString("N0"))
        lstResults.Items.Add("   Butler: $" & CalculateAverageIncome("Butler").ToString("N0"))
        lstResults.Items.Add("Kentucky:")
        lstResults.Items.Add("   Boone: $" & CalculateAverageIncome("Boone").ToString("N0"))
        lstResults.Items.Add("   Kenton: $" & CalculateAverageIncome("Kenton").ToString("N0"))
    End Sub

    Private Sub btnPercentHouseholdsInPoverty_Click(sender As Object, e As EventArgs) Handles btnPercentHouseholdsInPoverty.Click
        lstResults.Items.Clear()
        lstResults.Items.Add("Percent Households in Poverty")
        lstResults.Items.Add("")
        lstResults.Items.Add("Ohio:")
        lstResults.Items.Add("   Hamilton: " & CalculatePovertyPercent("Hamilton").ToString("N0") & "%")
        lstResults.Items.Add("   Butler: " & CalculatePovertyPercent("Butler").ToString("N0") & "%")
        lstResults.Items.Add("Kentucky:")
        lstResults.Items.Add("   Boone: " & CalculatePovertyPercent("Boone").ToString("N0") & "%")
        lstResults.Items.Add("   Kenton: " & CalculatePovertyPercent("Kenton").ToString("N0") & "%")
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub cboCountyAndState_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCountyAndState.SelectedIndexChanged

    End Sub
End Class