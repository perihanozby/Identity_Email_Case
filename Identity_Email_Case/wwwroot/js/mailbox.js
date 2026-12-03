
document.addEventListener("DOMContentLoaded", function () {

    const dateElements = document.querySelectorAll(
        ".postiva-message-date"
    );

    dateElements.forEach(function (element) {

        const utcDate = element.getAttribute("datetime");

        if (!utcDate) {
            return;
        }

        const localDate = new Date(utcDate);

        if (Number.isNaN(localDate.getTime())) {
            return;
        }

        const today = new Date();

        const isToday =
            localDate.toDateString() === today.toDateString();

        const isFullDate =
            element.dataset.format === "full";

        let options;

        if (isFullDate) {

            options = {
                day: "numeric",
                month: "short",
                year: "numeric",
                hour: "2-digit",
                minute: "2-digit",
                hour12: false
            };

        } else if (isToday) {

            options = {
                hour: "2-digit",
                minute: "2-digit",
                hour12: false
            };

        } else {

            options = {
                day: "numeric",
                month: "short",
                ...(localDate.getFullYear() !== today.getFullYear()
                    ? { year: "numeric" }
                    : {})
            };

        }

        element.textContent =
            new Intl.DateTimeFormat("en-GB", options)
                .format(localDate);

        element.title =
            localDate.toLocaleString("en-GB");

    });

});
