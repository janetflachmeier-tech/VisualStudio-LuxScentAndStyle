
document.addEventListener("DOMContentLoaded", function () {
    const heroText = document.querySelector("h1.display-4");
    heroText.style.opacity = 0;
    heroText.style.transition = "opacity 2s ease-in-out";
    setTimeout(() => {
        heroText.style.opacity = 1;
    }, 500);
});


document.querySelectorAll(".btn-dark").forEach(button => {
    button.addEventListener("mouseover    button.addEventListener("mouseover", () => {
        button.style.backgroundColor = "#555";
});
button.addEventListener("mouseout", () => {
    button.style.backgroundColor = "#000";
});


