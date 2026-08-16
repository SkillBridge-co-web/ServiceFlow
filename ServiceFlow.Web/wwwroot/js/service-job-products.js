document.addEventListener("DOMContentLoaded", function () {

    const container =
        document.getElementById("product-items");

    const addButton =
        document.getElementById("add-product");

    const template =
        document.getElementById("product-row-template");

    if (!container || !addButton || !template) {
        return;
    }

    function updateIndexes() {

        const rows =
            container.querySelectorAll(".product-row");

        rows.forEach((row, index) => {

            const select =
                row.querySelector(".product-select");

            const quantity =
                row.querySelector(".product-quantity");

            if (select) {
                select.name =
                    `ServiceJob.Items[${index}].ProductId`;

                select.id =
                    `ServiceJob_Items_${index}__ProductId`;
            }

            if (quantity) {
                quantity.name =
                    `ServiceJob.Items[${index}].Quantity`;

                quantity.id =
                    `ServiceJob_Items_${index}__Quantity`;
            }
        });
    }

    addButton.addEventListener(
        "click",
        function () {

            const clone =
                template.content.cloneNode(true);

            container.appendChild(clone);

            updateIndexes();
        });

    container.addEventListener(
        "click",
        function (event) {

            if (!event.target.classList.contains(
                "remove-product")) {
                return;
            }

            const rows =
                container.querySelectorAll(
                    ".product-row");

            if (rows.length <= 1) {
                return;
            }

            event.target
                .closest(".product-row")
                .remove();

            updateIndexes();
        });

    updateIndexes();
});