
let count = 0;

// Get HTML elements
const countDisplay = document.getElementById("count");
const addButton = document.getElementById("addButton");
const resetButton = document.getElementById("resetButton");
const message = document.getElementById("message");
const progressFill = document.getElementById("progress-fill");
const progressText = document.getElementById("progress-text");

// Update the counter display
function updateDisplay() {
    countDisplay.textContent = count;

    // Update progress towards the next milestone
    let progress = (count % 10) * 10;

    progressFill.style.width = progress + "%";
    progressText.textContent = (count % 10) + " / 10";

    // Update message
    if (count === 0) {
        message.textContent = "Ready when you are!";
    } else if (count % 10 === 0) {
        message.textContent = "Amazing! You reached a milestone! ✨";
    } else {
        message.textContent = "You're doing great. Keep going! ✨";
    }

    // Small number animation
    countDisplay.classList.remove("pop");
    void countDisplay.offsetWidth;
    countDisplay.classList.add("pop");
}

// Add button functionality
addButton.addEventListener("click", function() {
    count++;
    updateDisplay();
});

// Reset button functionality
resetButton.addEventListener("click", function() {
    count = 0;
    updateDisplay();
});
