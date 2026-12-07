(function () {
    var MAX_AVATAR_BYTES = 2 * 1024 * 1024;

    var profileLoading = document.getElementById("profileLoading");
    var profileFormsWrap = document.getElementById("profileFormsWrap");

    var personalForm = document.getElementById("personalInfoForm");
    var photoField = document.getElementById("photoField");
    var avatarPreview = document.getElementById("profileAvatarPreview");
    var changePhotoBtn = document.getElementById("changePhotoBtn");
    var photoInput = document.getElementById("profilePhotoInput");
    var usernameInput = document.getElementById("profUsername");
    var firstNameInput = document.getElementById("profFirstName");
    var lastNameInput = document.getElementById("profLastName");
    var phoneInput = document.getElementById("profPhone");
    var addressInput = document.getElementById("profAddress");
    var saveProfileBtn = document.getElementById("saveProfileBtn");

    var passwordForm = document.getElementById("resetPasswordForm");
    var currentPassInput = document.getElementById("currentPassword");
    var newPassInput = document.getElementById("newPassword");
    var confirmPassInput = document.getElementById("confirmNewPassword");
    var updatePasswordBtn = document.getElementById("updatePasswordBtn");

    var selectedPhotoFile = null;

    BmFormat.attachImageFallback(avatarPreview, "/images/default-avatar.svg");

    changePhotoBtn.addEventListener("click", function () {
        photoInput.click();
    });

    photoInput.addEventListener("change", function () {
        var file = photoInput.files && photoInput.files[0];
        if (!file) {
            return;
        }
        if (!BmFormat.isAllowedImageFile(file)) {
            photoInput.value = "";
            selectedPhotoFile = null;
            BmUi.setFieldError(photoField, "Format foto harus JPG atau PNG.");
            return;
        }
        if (file.size > MAX_AVATAR_BYTES) {
            photoInput.value = "";
            selectedPhotoFile = null;
            BmUi.setFieldError(photoField, "Ukuran foto melebihi batas maksimal 2MB.");
            return;
        }
        selectedPhotoFile = file;
        BmUi.setFieldError(photoField, "");
        avatarPreview.dataset.fallbackApplied = "";
        avatarPreview.src = URL.createObjectURL(file);
    });

    [firstNameInput, lastNameInput, phoneInput, addressInput, currentPassInput, newPassInput, confirmPassInput].forEach(function (ctrl) {
        ctrl.addEventListener("input", function () {
            BmUi.setFieldError(ctrl, "");
        });
    });

    async function loadProfile() {
        try {
            var res = await fetch("/api/proxy/profile");
            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }
            var data = await res.json().catch(function () { return null; });
            if (!res.ok || !data) {
                profileLoading.textContent = "Gagal memuat data profil.";
                return;
            }

            usernameInput.value = data.username || "";
            firstNameInput.value = data.firstName || "";
            lastNameInput.value = data.lastName || "";
            phoneInput.value = data.phoneNumber || "";
            addressInput.value = data.address || "";
            avatarPreview.dataset.fallbackApplied = "";
            avatarPreview.src = BmFormat.avatarUrl(data.avatarUrl);

            profileLoading.hidden = true;
            profileFormsWrap.hidden = false;
        } catch (err) {
            profileLoading.textContent = "Gagal memuat data profil.";
        }
    }

    personalForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        var firstInvalid = null;
        function fail(ctrl, message) {
            BmUi.setFieldError(ctrl, message);
            if (!firstInvalid) {
                firstInvalid = ctrl;
            }
        }

        if (selectedPhotoFile) {
            if (!BmFormat.isAllowedImageFile(selectedPhotoFile)) {
                fail(photoField, "Format foto harus JPG atau PNG.");
            } else if (selectedPhotoFile.size > MAX_AVATAR_BYTES) {
                fail(photoField, "Ukuran foto melebihi batas maksimal 2MB.");
            } else {
                BmUi.setFieldError(photoField, "");
            }
        }

        var firstName = firstNameInput.value.trim();
        if (!firstName) {
            fail(firstNameInput, "First Name wajib diisi.");
        } else {
            BmUi.setFieldError(firstNameInput, "");
        }

        var phone = phoneInput.value.trim();
        if (!phone) {
            fail(phoneInput, "Phone Number wajib diisi.");
        } else if (!/^\d+$/.test(phone)) {
            fail(phoneInput, "Phone Number wajib berupa angka murni.");
        } else {
            BmUi.setFieldError(phoneInput, "");
        }

        var address = addressInput.value.trim();
        if (!address) {
            fail(addressInput, "Address wajib diisi.");
        } else {
            BmUi.setFieldError(addressInput, "");
        }

        if (firstInvalid) {
            if (firstInvalid.focus) {
                firstInvalid.focus();
            }
            return;
        }

        var fd = new FormData();
        fd.append("firstName", firstName);
        fd.append("lastName", lastNameInput.value.trim());
        fd.append("phoneNumber", phone);
        fd.append("address", address);
        if (selectedPhotoFile) {
            fd.append("photo", selectedPhotoFile);
        }

        saveProfileBtn.disabled = true;
        try {
            var res = await fetch("/api/proxy/profile", {
                method: "PUT",
                body: fd
            });

            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }

            var payload = await res.json().catch(function () { return null; });
            if (!res.ok) {
                var errMsg = payload && payload.message ? payload.message : "Gagal memperbarui profil.";
                await BmUi.showAlert("Gagal", errMsg);
                return;
            }

            selectedPhotoFile = null;
            photoInput.value = "";
            if (window.BmNavbar && payload) {
                window.BmNavbar.updateAvatar(payload.avatarUrl);
            }
            await BmUi.showAlert("Berhasil", "Profil berhasil diperbarui!");
        } catch (err) {
            await BmUi.showAlert("Error", "Tidak dapat terhubung ke server.");
        } finally {
            saveProfileBtn.disabled = false;
        }
    });

    passwordForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        var firstInvalid = null;
        function fail(ctrl, message) {
            BmUi.setFieldError(ctrl, message);
            if (!firstInvalid) {
                firstInvalid = ctrl;
            }
        }

        if (!currentPassInput.value) {
            fail(currentPassInput, "Current Password wajib diisi.");
        } else {
            BmUi.setFieldError(currentPassInput, "");
        }

        if (!newPassInput.value) {
            fail(newPassInput, "New Password wajib diisi.");
        } else {
            BmUi.setFieldError(newPassInput, "");
        }

        if (!confirmPassInput.value) {
            fail(confirmPassInput, "Confirm New Password wajib diisi.");
        } else if (newPassInput.value !== confirmPassInput.value) {
            fail(confirmPassInput, "Sandi baru tidak cocok");
        } else {
            BmUi.setFieldError(confirmPassInput, "");
        }

        if (firstInvalid) {
            firstInvalid.focus();
            return;
        }

        updatePasswordBtn.disabled = true;
        try {
            var res = await fetch("/api/proxy/profile/password", {
                method: "PUT",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    currentPassword: currentPassInput.value,
                    newPassword: newPassInput.value,
                    confirmNewPassword: confirmPassInput.value
                })
            });

            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }

            var payload = await res.json().catch(function () { return null; });
            if (!res.ok) {
                var errMsg = payload && payload.message ? payload.message : "Gagal memperbarui kata sandi.";
                await BmUi.showAlert("Gagal", errMsg);
                return;
            }

            currentPassInput.value = "";
            newPassInput.value = "";
            confirmPassInput.value = "";
            await BmUi.showAlert("Berhasil", "Kata sandi berhasil diperbarui!");
        } catch (err) {
            await BmUi.showAlert("Error", "Tidak dapat terhubung ke server.");
        } finally {
            updatePasswordBtn.disabled = false;
        }
    });

    loadProfile();
})();
