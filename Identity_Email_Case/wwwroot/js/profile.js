document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // PROFILE PHOTO SELECTION
    // ==========================================

    const photoInput =
        document.getElementById("profilePhotoInput");

    const selectButton =
        document.getElementById("selectPhotoButton");

    const uploadButton =
        document.getElementById("uploadPhotoButton");

    const fileNameElement =
        document.getElementById("selectedPhotoName");

    const errorElement =
        document.getElementById("photoValidationError");

    const uploadForm =
        document.getElementById("uploadPhotoForm");

    const maxFileSize = 2 * 1024 * 1024;

    const allowedExtensions = /\.(jpg|jpeg|png)$/i;

    function validatePhoto() {

        if (!photoInput) {
            return false;
        }

        const file = photoInput.files[0];

        if (errorElement) {
            errorElement.textContent = "";
        }

        if (fileNameElement) {
            fileNameElement.textContent = "";
        }

        if (uploadButton) {
            uploadButton.hidden = true;
        }

        if (!file) {
            return false;
        }

        if (!allowedExtensions.test(file.name)) {

            if (errorElement) {
                errorElement.textContent =
                    "Only JPG, JPEG and PNG images are allowed.";
            }

            photoInput.value = "";

            return false;
        }

        if (file.size > maxFileSize) {

            if (errorElement) {
                errorElement.textContent =
                    "Profile photo cannot exceed 2 MB.";
            }

            photoInput.value = "";

            return false;
        }

        if (fileNameElement) {
            fileNameElement.textContent =
                file.name + " — " +
                (file.size / 1024).toFixed(1) + " KB";
        }

        if (uploadButton) {
            uploadButton.hidden = false;
        }

        return true;
    }

    if (selectButton && photoInput) {

        selectButton.addEventListener("click", function () {

            photoInput.click();

        });
    }

    if (photoInput) {

        photoInput.addEventListener(
            "change",
            validatePhoto
        );
    }

    if (uploadForm) {

        uploadForm.addEventListener("submit", function (event) {

            if (!validatePhoto()) {

                event.preventDefault();

                return;
            }

            if (uploadButton) {

                uploadButton.disabled = true;

                uploadButton.textContent = "Uploading...";
            }

            if (selectButton) {
                selectButton.disabled = true;
            }
        });
    }


    // ==========================================
    // SHOW / HIDE PASSWORD
    // ==========================================

    const passwordButtons =
        document.querySelectorAll(
            ".profile-password-toggle"
        );

    passwordButtons.forEach(function (button) {

        button.addEventListener("click", function () {

            const wrapper = button.closest(
                ".profile-password-wrapper"
            );

            const input = wrapper?.querySelector("input");

            const icon = button.querySelector(
                ".material-symbols-outlined"
            );

            if (!input) {
                return;
            }

            const showPassword =
                input.type === "password";

            input.type =
                showPassword ? "text" : "password";

            button.setAttribute(
                "aria-label",
                showPassword
                    ? "Hide password"
                    : "Show password"
            );

            button.setAttribute(
                "aria-pressed",
                String(showPassword)
            );

            if (icon) {

                icon.textContent =
                    showPassword
                        ? "visibility_off"
                        : "visibility";
            }
        });
    });

});