document.querySelectorAll("[data-auto-dismiss]").forEach(notification => {
    const timeout = window.setTimeout(() => notification.remove(), 3000);
    notification.querySelector("[data-dismiss-notification]").addEventListener("click", () => {
        window.clearTimeout(timeout);
        notification.remove();
    });
});

document.querySelectorAll("form[data-confirm]").forEach(form => {
    form.addEventListener("submit", event => {
        if (form.dataset.confirm && !window.confirm(form.dataset.confirm)) {
            event.preventDefault();
        }
    });
});

const size = document.querySelector(".add-form #size");
const quantity = document.querySelector(".add-form #quantity");
if (size && quantity) {
    size.addEventListener("change", () => {
        const stock = size.selectedOptions[0]?.dataset.stock;
        if (stock) {
            quantity.max = stock;
            if (quantity.valueAsNumber > Number(stock)) {
                quantity.value = stock;
            }
        } else {
            quantity.removeAttribute("max");
        }
    });
}

const revenueMonth = document.getElementById("revenue-month");
const revenueAmount = document.getElementById("revenue-amount");
if (revenueMonth && revenueAmount) {
    const updateRevenue = () => {
        const selectedMonth = revenueMonth.selectedOptions[0];
        if (selectedMonth) {
            revenueAmount.value = selectedMonth.dataset.revenue;
        }
    };
    revenueMonth.addEventListener("change", updateRevenue);
    window.addEventListener("pageshow", updateRevenue);
    updateRevenue();
}
