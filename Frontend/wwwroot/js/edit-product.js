(function () {
    var root = document.getElementById("editRoot");
    var productId = root.dataset.productId;

    var loadingEl = document.getElementById("editLoading");
    var form = document.getElementById("editProductForm");
    var managePhotosField = document.getElementById("managePhotosField");
    var photoGrid = document.getElementById("managePhotoGrid");
    var addPhotoInput = document.getElementById("addPhotoInput");
    var nameInput = document.getElementById("editItemName");
    var priceInput = document.getElementById("editItemPrice");
    var descInput = document.getElementById("editItemDesc");
    var saveBtn = document.getElementById("saveProductBtn");

    var existingImages = [];
    var newFiles = [];

    function renderPhotos() {
        photoGrid.textContent = "";

        existingImages.forEach(function (imgItem) {
            var tile = document.createElement("div");
            tile.className = "photo-tile";

            var img = document.createElement("img");
            img.src = BmFormat.mediaUrl(imgItem.imageUrl);
            img.alt = "Product photo";
            BmFormat.attachImageFallback(img, "/images/placeholder.svg");
            tile.appendChild(img);

            var removeBtn = document.createElement("button");
            removeBtn.type = "button";
            removeBtn.className = "photo-remove-btn";
            removeBtn.setAttribute("aria-label", "Remove photo");
            removeBtn.textContent = "X";
            removeBtn.addEventListener("click", function () {
                existingImages = existingImages.filter(function (x) {
                    return x.idProductImage !== imgItem.idProductImage;
                });
                BmUi.setFieldError(managePhotosField, "");
                renderPhotos();
            });
            tile.appendChild(removeBtn);

            photoGrid.appendChild(tile);
        });

        newFiles.forEach(function (file, index) {
            var tile = document.createElement("div");
            tile.className = "photo-tile";

            var img = document.createElement("img");
            img.src = URL.createObjectURL(file);
            img.alt = file.name;
            tile.appendChild(img);

            var removeBtn = document.createElement("button");
            removeBtn.type = "button";
            removeBtn.className = "photo-remove-btn";
            removeBtn.setAttribute("aria-label", "Remove new photo");
            removeBtn.textContent = "X";
            removeBtn.addEventListener("click", function () {
                newFiles.splice(index, 1);
                BmUi.setFieldError(managePhotosField, "");
                renderPhotos();
            });
            tile.appendChild(removeBtn);

            photoGrid.appendChild(tile);
        });

        if (existingImages.length + newFiles.length < 10) {
            var addBtn = document.createElement("button");
            addBtn.type = "button";
            addBtn.className = "photo-add-btn";
            addBtn.textContent = "+ Add Photo";
            addBtn.addEventListener("click", function () {
                addPhotoInput.click();
            });
            photoGrid.appendChild(addBtn);
        }
    }

    addPhotoInput.addEventListener("change", function () {
        var picked = addPhotoInput.files ? Array.prototype.slice.call(addPhotoInput.files) : [];
        addPhotoInput.value = "";
        if (picked.length === 0) {
            return;
        }

        for (var i = 0; i < picked.length; i += 1) {
            if (!BmFormat.isAllowedImageFile(picked[i])) {
                BmUi.setFieldError(managePhotosField, "Format foto harus .jpg, .jpeg, atau .png.");
                return;
            }
        }

        if (existingImages.length + newFiles.length + picked.length > 10) {
            BmUi.setFieldError(managePhotosField, "Maksimal 10 foto produk.");
            return;
        }

        picked.forEach(function (f) {
            newFiles.push(f);
        });
        BmUi.setFieldError(managePhotosField, "");
        renderPhotos();
    });

    [nameInput, priceInput, descInput].forEach(function (ctrl) {
        ctrl.addEventListener("input", function () {
            BmUi.setFieldError(ctrl, "");
        });
    });

    async function loadProduct() {
        try {
            var res = await fetch("/api/proxy/products/" + encodeURIComponent(productId));
            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }
            var data = await res.json().catch(function () { return null; });
            if (!res.ok || !data) {
                loadingEl.textContent = (data && data.message) ? data.message : "Produk tidak ditemukan.";
                return;
            }
            if (!data.isOwner) {
                loadingEl.textContent = "Anda tidak memiliki izin untuk mengedit produk ini.";
                return;
            }

            existingImages = (data.images || []).slice();
            nameInput.value = data.name || "";
            priceInput.value = String(Math.round(Number(data.price) || 0));
            descInput.value = data.description || "";

            loadingEl.hidden = true;
            form.hidden = false;
            renderPhotos();
        } catch (err) {
            loadingEl.textContent = "Gagal memuat data produk.";
        }
    }

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        var firstInvalid = null;
        function fail(ctrl, message) {
            BmUi.setFieldError(ctrl, message);
            if (!firstInvalid) {
                firstInvalid = ctrl;
            }
        }

        var totalPhotos = existingImages.length + newFiles.length;
        if (totalPhotos < 1 || totalPhotos > 10) {
            fail(managePhotosField, "Jumlah foto minimal 1 dan maksimal 10.");
        } else {
            BmUi.setFieldError(managePhotosField, "");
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
            fail(priceInput, "Price wajib berupa angka murni tanpa titik atau koma dan lebih dari 0.");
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
            if (firstInvalid.focus) {
                firstInvalid.focus();
            }
            return;
        }

        var fd = new FormData();
        fd.append("name", cleanName);
        fd.append("price", cleanPrice);
        fd.append("description", cleanDesc);
        existingImages.forEach(function (imgItem) {
            fd.append("keepImageIds", imgItem.idProductImage);
        });
        newFiles.forEach(function (file) {
            fd.append("newPhotos", file);
        });

        saveBtn.disabled = true;
        try {
            var res = await fetch("/api/proxy/products/" + encodeURIComponent(productId), {
                method: "PUT",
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
                var msg = payload && payload.message ? payload.message : "Gagal menyimpan perubahan produk.";
                await BmUi.showAlert("Gagal", msg);
                return;
            }

            await BmUi.showAlert("Berhasil", "Perubahan produk berhasil disimpan!");
            window.location.href = "/ProductDetail/" + encodeURIComponent(productId);
        } catch (err) {
            await BmUi.showAlert("Koneksi Terputus", "Koneksi terputus saat mengunggah, silakan coba lagi");
        } finally {
            saveBtn.disabled = false;
        }
    });

    loadProduct();
})();
