const form = document.getElementById('ct');
const se = document.getElementById('ctc');
const btns = document.querySelector('button');
console.log(btns);

btns.addEventListener('click', (e) => {
    e.preventDefault();
    e.stopPropagation();

    if (se.value != "Select a category") {
        fetch(`/${se.value}`)
            .then((res) => res.text()) // <-- Corrected here
            .then((restext) => {
                const prod = document.getElementById("prod");
                if (prod) {
                    prod.innerHTML = restext;
                } else {
                    console.warn('Element with id "prod" not found.');
                }
            })
            .catch((err) => {
                console.error("Error fetching data:", err);
                const p = document.createElement("p");
                p.id = "wcat";
                p.textContent = "An error occurred while fetching the category data.";
                document.body.appendChild(p);
            });

    } else {
        const p = document.createElement("p");
        p.id = "wcat";
        p.textContent = "Please select a valid category.";
        document.body.appendChild(p);
    }
});
