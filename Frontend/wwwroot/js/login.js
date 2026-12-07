(function () {
    var form = document.getElementById("loginForm");
    var usernameInput = document.getElementById("username");
    var passwordInput = document.getElementById("password");
    var submitBtn = document.getElementById("loginSubmitBtn");

    [usernameInput, passwordInput].forEach(function (input) {
        input.addEventListener("input", function () {
            if (input.value.trim()) {
                BmUi.setFieldError(input, "");
            }
        });
    });

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        var trimmedUsername = usernameInput.value.trim();
        usernameInput.value = trimmedUsername;

        var firstInvalid = null;

        if (!trimmedUsername) {
            BmUi.setFieldError(usernameInput, "Username wajib diisi.");
            firstInvalid = firstInvalid || usernameInput;
        } else {
            BmUi.setFieldError(usernameInput, "");
        }

        if (!passwordInput.value) {
            BmUi.setFieldError(passwordInput, "Password wajib diisi.");
            firstInvalid = firstInvalid || passwordInput;
        } else {
            BmUi.setFieldError(passwordInput, "");
        }

        if (firstInvalid) {
            firstInvalid.focus();
            return;
        }

        submitBtn.disabled = true;
        try {
            var response = await fetch("/api/proxy/auth/login", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    username: trimmedUsername,
                    password: passwordInput.value
                })
            });

            var payload = await response.json().catch(function () { return null; });
            if (response.status === 429) {
                await BmUi.showAlert("Peringatan", "Terlalu banyak percobaan, coba lagi nanti");
                return;
            }
            if (!response.ok) {
                var msg = payload && payload.message ? payload.message : "Username atau password salah";
                await BmUi.showAlert("Login Gagal", msg);
                return;
            }

            window.location.href = "/";
        } catch (err) {
            await BmUi.showAlert("Error", "Tidak dapat terhubung ke server.");
        } finally {
            submitBtn.disabled = false;
        }
    });
})();
