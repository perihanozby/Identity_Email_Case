document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // PASSWORD VISIBILITY
    // ==========================================

    const toggleButtons = document.querySelectorAll(
        "[data-password-toggle]"
    );

    toggleButtons.forEach(function (button) {

        button.addEventListener("click", function () {

            const inputId =
                button.dataset.passwordToggle;

            const input =
                document.getElementById(inputId);

            if (!input) {
                return;
            }

            const isHidden =
                input.type === "password";

            input.type =
                isHidden ? "text" : "password";

            button.textContent =
                isHidden ? "Hide" : "Show";

            button.setAttribute(
                "aria-label",
                isHidden
                    ? "Hide password"
                    : "Show password"
            );

            button.setAttribute(
                "aria-pressed",
                String(isHidden)
            );

        });

    });


    // ==========================================
    // PASSWORD REQUIREMENTS
    // ==========================================

    const passwordInput =
        document.getElementById("Password");

    function updatePasswordRequirements() {

        if (!passwordInput) {
            return;
        }

        const password =
            passwordInput.value;

        const rules = {

            length:
                password.length >= 8,

            uppercase:
                /[A-Z]/.test(password),

            lowercase:
                /[a-z]/.test(password),

            number:
                /[0-9]/.test(password),

            special:
                /[^a-zA-Z0-9]/.test(password)

        };

        Object.entries(rules)
            .forEach(function ([rule, isValid]) {

                const element =
                    document.querySelector(
                        `[data-password-rule="${rule}"]`
                    );

                if (element) {

                    element.classList.toggle(
                        "is-valid",
                        isValid
                    );

                }

            });

    }

    passwordInput?.addEventListener(
        "input",
        updatePasswordRequirements
    );

    updatePasswordRequirements();


    // ==========================================
    // PREVENT MULTIPLE SUBMISSIONS
    // ==========================================

    const forms = document.querySelectorAll(
        "[data-reset-form]"
    );

    forms.forEach(function (form) {

        const submitButton =
            form.querySelector(
                "[data-submit-button]"
            );

        if (!submitButton) {
            return;
        }

        const originalText =
            submitButton.textContent.trim();

        let isSubmitting = false;

        form.addEventListener("submit", function (event) {

            if (isSubmitting) {

                event.preventDefault();

                return;
            }

            // jQuery Unobtrusive Validation

            if (
                window.jQuery &&
                typeof window.jQuery.fn.valid === "function"
            ) {

                if (!window.jQuery(form).valid()) {

                    event.preventDefault();

                    return;
                }

            }

            if (!form.checkValidity()) {

                event.preventDefault();

                return;
            }

            isSubmitting = true;

            submitButton.disabled = true;

            submitButton.textContent =
                submitButton.dataset.loadingText
                || "Please wait...";

        });

        // Restore button when browser navigates back.

        window.addEventListener("pageshow", function () {

            isSubmitting = false;

            submitButton.disabled = false;

            submitButton.textContent =
                originalText;

        });

    });

});