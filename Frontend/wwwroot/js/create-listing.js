(function () {
    var form = document.getElementById("createListingForm");
    var photosInput = document.getElementById("photosInput");
    var photosPreview = document.getElementById("photosPreview");
    var nameInput = document.getElementById("itemName");
    var priceInput = document.getElementById("itemPrice");
    var descInput = document.getElementById("itemDescription");
    var submitBtn = document.getElementById("submitListingBtn");

    function validatePhotos() {
        var files = photosInput.files ? Array.prototype.slice.call(photosInput.files) : [];
        if (files.length < 1 || files.length > 10) {
            return "Pilih minimal 1 dan maksimal 10 foto produk.";
        }
        for (var i = 0; i < files.length; i += 1) {
            if (!BmFormat.isAllowedImageFile(files[i])) {
                return "Format file harus .jpg, .jpeg, atau .png.";
            }
        }
        return "";
    }

    function renderPreviews() {
        photosPreview.textContent = "";
        var files = photosInput.files ? Array.prototype.slice.call(photosInput.files) : [];
        files.slice(0, 10).forEach(function (file) {
            if (!BmFormat.isAllowedImageFile(file)) {
                return;
            }
            var tile = document.createElement("div");
            tile.className = "photo-tile";
            var img = document.createElement("img");
            img.alt = file.name;
            img.src = URL.createObjectURL(file);
            tile.appendChild(img);
            photosPreview.appendChild(tile);
        });
    }

    photosInput.addEventListener("change", function () {
        var err = validatePhotos();
        BmUi.setFieldError(photosInput, err);
        renderPreviews();
    });

    [nameInput, priceInput, descInput].forEach(function (ctrl) {
        ctrl.addEventListener("input", function () {
            BmUi.setFieldError(ctrl, "");
        });
    });

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        var firstInvalid = null;
        function fail(ctrl, message) {
            BmUi.setFieldError(ctrl, message);
            if (!firstInvalid) {
                firstInvalid = ctrl;
            }
        }

        var photoErr = validatePhotos();
        if (photoErr) {
            fail(photosInput, photoErr);
        } else {
            BmUi.setFieldError(photosInput, "");
        }

        var cleanName = nameInput.value.trim();
        if (!cleanName) {
            fail(nameInput, "Item Name wajib diisi.");
        } else {
            BmUi.setFieldError(nameInput, "");
        }

        var cleanPrice = priceInput.value.trim();
        if (!cleanPrice) {
            fail(priceInput, "Price (IDR) wajib diisi.");
        } else if (!/^\d+$/.test(cleanPrice) || Number(cleanPrice) <= 0) {
            fail(priceInput, "Price harus berupa angka murni lebih dari 0.");
        } else {
            BmUi.setFieldError(priceInput, "");
        }

        var cleanDesc = descInput.value.trim();
        if (!cleanDesc) {
            fail(descInput, "Description wajib diisi.");
        } else if (cleanDesc.length > 2000) {
            fail(descInput, "Description maksimal 2000 karakter.");
        } else {
            BmUi.setFieldError(descInput, "");
        }

        if (firstInvalid) {
            firstInvalid.focus();
            return;
        }

        var fd = new FormData();
        fd.append("name", cleanName);
        fd.append("price", cleanPrice);
        fd.append("description", cleanDesc);
        Array.prototype.forEach.call(photosInput.files, function (file) {
            fd.append("photos", file);
        });

        submitBtn.disabled = true;
        try {
            var res = await fetch("/api/proxy/products", {
                method: "POST",
                body: fd
            });

            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }

            if (res.status === 503 || res.status === 504) {
                await BmUi.showAlert("Koneksi Terputus", "Koneksi terputus saat mengunggah, silakan coba lagi");
                return;
            }

            var payload = await res.json().catch(function () { return null; });
            if (!res.ok) {
                var msg = payload && payload.message ? payload.message : "Gagal menambahkan produk.";
                await BmUi.showAlert("Gagal", msg);
                return;
            }

            await BmUi.showAlert("Berhasil", "Produk berhasil ditambahkan!");
            window.location.href = "/";
        } catch (err) {
            await BmUi.showAlert("Koneksi Terputus", "Koneksi terputus saat mengunggah, silakan coba lagi");
        } finally {
            submitBtn.disabled = false;
        }
    });
})();
