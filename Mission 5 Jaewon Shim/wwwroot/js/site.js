// Wait for the document to be fully loaded
$(document).ready(function () {

    // Event listener for the Calculate button click
    $("#btnCalculate").click(function () {

        // 1. Get values from the input fields
        var hours = $("#hours").val();
        var rate = $("#rate").val();

        // 2. Validate input: Check if hours is a positive number
        if (hours > 0) {
            // Perform the calculation
            var total = hours * rate;

            // Display the result with 2 decimal places
            $("#total").val(total.toFixed(2));
        } else {
            // Show alert if input is invalid
            alert("Please enter a valid positive number for hours.");

            // Clear the total box and focus back to hours input
            $("#total").val("");
            $("#hours").val("").focus();
        }
    });
});