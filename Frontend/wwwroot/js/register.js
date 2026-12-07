(function () {
    var form = document.getElementById("registerForm");
    var usernameInput = document.getElementById("regUsername");
    var firstNameInput = document.getElementById("regFirstName");
    var lastNameInput = document.getElementById("regLastName");
    var passwordInput = document.getElementById("regPassword");
    var retypeInput = document.getElementById("regRetypePassword");
    var birthDateInput = document.getElementById("regBirthDate");
    var genderSelect = document.getElementById("regGender");
    var phoneInput = document.getElementById("regPhone");
    var addressInput = document.getElementById("regAddress");
    var submitBtn = document.getElementById("registerSubmitBtn");

    var controls = [
        usernameInput,
        firstNameInput,
        lastNameInput,
        passwordInput,
        retypeInput,
        birthDateInput,
        genderSelect,
        phoneInput,
        addressInput
    ];

    controls.forEach(function (ctrl) {
        ctrl.addEventListener("input", function () {
            BmUi.setFieldError(ctrl, "");
        });
        ctrl.addEventListener("change", function () {
            BmUi.setFieldError(ctrl, "");
        });
    });

    function validateBirthDate(raw) {
        if (!raw) {
            return "Tanggal lahir wajib diisi.";
        }
        var parts = raw.split("-");
        if (parts.length !== 3) {
            return "Format tanggal lahir tidak valid.";
        }
        var year = Number(parts[0]);
        var month = Number(parts[1]) - 1;
        var day = Number(parts[2]);
        var dob = new Date(year, month, day);
        var today = new Date();
        today.setHours(0, 0, 0, 0);

        if (isNaN(dob.getTime()) || dob > today) {
            return "Tanggal lahir tidak boleh di masa depan.";
        }

        var minAgeDate = new Date(today.getFullYear() - 13, today.getMonth(), today.getDate());
        if (dob > minAgeDate) {
            return "Usia minimal pendaftaran adalah 13 tahun.";
        }
        return "";
    }

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        usernameInput.value = usernameInput.value.trim();
        var firstInvalid = null;

        function fail(ctrl, message) {
            BmUi.setFieldError(ctrl, message);
            if (!firstInvalid) {
                firstInvalid = ctrl;
            }
        }

        if (!usernameInput.value) {
            fail(usernameInput, "Username wajib diisi.");
        } else {
            BmUi.setFieldError(usernameInput, "");
        }

        if (!firstNameInput.value.trim()) {
            fail(firstNameInput, "First Name wajib diisi.");
        } else {
            BmUi.setFieldError(firstNameInput, "");
        }

        if (!lastNameInput.value.trim()) {
            fail(lastNameInput, "Last Name wajib diisi.");
        } else {
            BmUi.setFieldError(lastNameInput, "");
        }

        if (!passwordInput.value) {
            fail(passwordInput, "Password wajib diisi.");
        } else {
            BmUi.setFieldError(passwordInput, "");
        }

        if (!retypeInput.value) {
            fail(retypeInput, "Re-type Password wajib diisi.");
        } else if (retypeInput.value !== passwordInput.value) {
            fail(retypeInput, "Kata sandi tidak cocok");
        } else {
            BmUi.setFieldError(retypeInput, "");
        }

        var dobErr = validateBirthDate(birthDateInput.value);
        if (dobErr) {
            fail(birthDateInput, dobErr);
        } else {
            BmUi.setFieldError(birthDateInput, "");
        }

        if (!genderSelect.value) {
            fail(genderSelect, "Gender wajib dipilih.");
        } else {
            BmUi.setFieldError(genderSelect, "");
        }

        var phoneVal = phoneInput.value.trim();
        if (!phoneVal) {
            fail(phoneInput, "Phone Number wajib diisi.");
        } else if (!/^\d+$/.test(phoneVal)) {
            fail(phoneInput, "Phone Number hanya boleh berisi angka.");
        } else {
            BmUi.setFieldError(phoneInput, "");
        }

        if (!addressInput.value.trim()) {
            fail(addressInput, "Address wajib diisi.");
        } else {
            BmUi.setFieldError(addressInput, "");
        }

        if (firstInvalid) {
            firstInvalid.focus();
            return;
        }

        submitBtn.disabled = true;
        try {
            var response = await fetch("/api/proxy/auth/register", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    username: usernameInput.value,
                    firstName: firstNameInput.value.trim(),
                    lastName: lastNameInput.value.trim(),
                    password: passwordInput.value,
                    confirmPassword: retypeInput.value,
                    birthDate: birthDateInput.value,
                    gender: genderSelect.value,
                    phoneNumber: phoneVal,
                    address: addressInput.value.trim()
                })
            });

            var payload = await response.json().catch(function () { return null; });
            if (response.status === 409) {
                var dupMsg = payload && payload.message
                    ? payload.message
                    : "Username telah digunakan, silakan pilih yang lain";
                BmUi.setFieldError(usernameInput, dupMsg);
                await BmUi.showAlert("Pendaftaran Gagal", dupMsg);
                usernameInput.focus();
                return;
            }
            if (!response.ok) {
                var errMsg = payload && payload.message ? payload.message : "Pendaftaran gagal.";
                await BmUi.showAlert("Pendaftaran Gagal", errMsg);
                return;
            }

            await BmUi.showAlert("Berhasil", "Registrasi berhasil!");
            window.location.href = "/Login";
        } catch (err) {
            await BmUi.showAlert("Error", "Tidak dapat terhubung ke server.");
        } finally {
            submitBtn.disabled = false;
        }
    });
})();
