(function () {
    var root = document.getElementById("detailRoot");
    var productId = root.dataset.productId;

    var backLink = document.getElementById("backLink");
    var sellerHeaderActions = document.getElementById("sellerHeaderActions");
    var markSoldBtn = document.getElementById("markSoldBtn");
    var deleteProductBtn = document.getElementById("deleteProductBtn");

    var detailLoading = document.getElementById("detailLoading");
    var detailContent = document.getElementById("detailContent");
    var editBtnWrap = document.getElementById("editBtnWrap");
    var editProductLink = document.getElementById("editProductLink");

    var mainImg = document.getElementById("mainProductImg");
    var galleryThumbs = document.getElementById("galleryThumbs");
    var detailTitle = document.getElementById("detailTitle");
    var detailSoldBadge = document.getElementById("detailSoldBadge");
    var detailPrice = document.getElementById("detailPrice");
    var detailDescription = document.getElementById("detailDescription");

    var sellerBox = document.getElementById("sellerBox");
    var sellerAvatarImg = document.getElementById("sellerAvatarImg");
    var sellerName = document.getElementById("sellerName");
    var sellerActive = document.getElementById("sellerActive");

    var commentForm = document.getElementById("commentForm");
    var commentInputWrap = document.getElementById("commentInputWrap");
    var commentInput = document.getElementById("commentInput");
    var commentSubmitBtn = document.getElementById("commentSubmitBtn");
    var commentList = document.getElementById("commentList");

    BmFormat.attachImageFallback(mainImg, "/images/placeholder.svg");
    BmFormat.attachImageFallback(sellerAvatarImg, "/images/default-avatar.svg");

    function renderComments(comments) {
        commentList.textContent = "";
        if (!comments || comments.length === 0) {
            var empty = document.createElement("div");
            empty.style.color = "var(--text-muted)";
            empty.style.fontSize = "13px";
            empty.textContent = "Belum ada komentar.";
            commentList.appendChild(empty);
            return;
        }

        comments.forEach(function (c) {
            var item = document.createElement("div");
            item.className = "comment-item";

            var author = document.createElement("span");
            author.className = "comment-author";
            author.textContent = c.authorName + (c.isSeller ? " (Seller)" : "") + ": ";
            item.appendChild(author);

            var msg = document.createElement("span");
            msg.textContent = c.message;
            item.appendChild(msg);

            commentList.appendChild(item);
        });
    }

    function renderGallery(images, productName) {
        galleryThumbs.textContent = "";
        var list = images && images.length > 0 ? images : [{ imageUrl: "" }];
        mainImg.dataset.fallbackApplied = "";
        mainImg.src = BmFormat.mediaUrl(list[0].imageUrl);
        mainImg.alt = productName || "Product";

        list.forEach(function (imgInfo, idx) {
            var btn = document.createElement("button");
            btn.type = "button";
            btn.className = "thumb-btn" + (idx === 0 ? " is-active" : "");
            btn.setAttribute("aria-label", "View image " + (idx + 1));

            var thumb = document.createElement("img");
            thumb.src = BmFormat.mediaUrl(imgInfo.imageUrl);
            thumb.alt = (productName || "Product") + " thumbnail " + (idx + 1);
            BmFormat.attachImageFallback(thumb, "/images/placeholder.svg");
            btn.appendChild(thumb);

            btn.addEventListener("click", function () {
                mainImg.dataset.fallbackApplied = "";
                mainImg.src = BmFormat.mediaUrl(imgInfo.imageUrl);
                var all = galleryThumbs.querySelectorAll(".thumb-btn");
                all.forEach(function (el) {
                    el.classList.remove("is-active");
                });
                btn.classList.add("is-active");
            });

            galleryThumbs.appendChild(btn);
        });
    }

    async function loadDetail() {
        try {
            var res = await fetch("/api/proxy/products/" + encodeURIComponent(productId));
            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }
            var data = await res.json().catch(function () { return null; });
            if (!res.ok) {
                detailLoading.textContent = (data && data.message) ? data.message : "Produk tidak ditemukan.";
                return;
            }

            detailLoading.hidden = true;
            detailContent.hidden = false;

            if (data.isOwner) {
                backLink.textContent = "← Back to My Listings";
                backLink.href = "/";
                sellerHeaderActions.style.display = "flex";
                editBtnWrap.hidden = false;
                editProductLink.href = "/EditProduct/" + encodeURIComponent(data.idProduct);
                sellerBox.hidden = true;
                commentInput.placeholder = "Reply to a comment...";
                commentSubmitBtn.textContent = "Reply";
                if (data.isSold) {
                    markSoldBtn.disabled = true;
                    markSoldBtn.textContent = "Sold";
                }
            } else {
                backLink.textContent = "← Back to Marketplace";
                backLink.href = "/";
                sellerHeaderActions.style.display = "none";
                editBtnWrap.hidden = true;
                sellerBox.hidden = false;
                if (data.seller) {
                    sellerAvatarImg.dataset.fallbackApplied = "";
                    sellerAvatarImg.src = BmFormat.avatarUrl(data.seller.avatarUrl);
                    sellerName.textContent = data.seller.fullName;
                    sellerActive.textContent = data.seller.lastLoginAt
                        ? "Active " + BmFormat.relativeTime(data.seller.lastLoginAt)
                        : "Active recently";
                }
                commentInput.placeholder = "Ask a question about this item...";
                commentSubmitBtn.textContent = "Post";
            }

            detailTitle.textContent = data.name;
            detailSoldBadge.hidden = !data.isSold;
            detailPrice.textContent = BmFormat.idr(data.price);
            detailDescription.textContent = data.description;

            renderGallery(data.images, data.name);
            renderComments(data.comments);
        } catch (err) {
            detailLoading.textContent = "Gagal memuat detail produk.";
        }
    }

    commentInput.addEventListener("input", function () {
        if (commentInput.value.trim()) {
            BmUi.setFieldError(commentInputWrap, "");
        }
    });

    commentForm.addEventListener("submit", async function (event) {
        event.preventDefault();
        var message = commentInput.value.trim();
        if (!message) {
            BmUi.setFieldError(commentInputWrap, "Komentar tidak boleh kosong");
            commentInput.focus();
            return;
        }
        if (message.length > 500) {
            BmUi.setFieldError(commentInputWrap, "Komentar maksimal 500 karakter.");
            commentInput.focus();
            return;
        }
        BmUi.setFieldError(commentInputWrap, "");

        commentSubmitBtn.disabled = true;
        try {
            var res = await fetch("/api/proxy/products/" + encodeURIComponent(productId) + "/comments", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ message: message })
            });

            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }

            var payload = await res.json().catch(function () { return null; });
            if (!res.ok) {
                var errMsg = payload && payload.message ? payload.message : "Gagal mengirim komentar.";
                BmUi.setFieldError(commentInputWrap, errMsg);
                return;
            }

            commentInput.value = "";
            await loadDetail();
            BmUi.showToast("Komentar berhasil dikirim.", "success");
        } catch (err) {
            BmUi.showToast("Gagal mengirim komentar.", "error");
        } finally {
            commentSubmitBtn.disabled = false;
        }
    });

    markSoldBtn.addEventListener("click", async function () {
        var confirmed = await BmUi.showConfirm(
            "Mark as Sold",
            "Tandai produk ini sebagai terjual? Pembeli tidak akan lagi melihat produk ini di Marketplace.",
            "Mark as Sold",
            false);
        if (!confirmed) {
            return;
        }

        markSoldBtn.disabled = true;
        try {
            var res = await fetch("/api/proxy/products/" + encodeURIComponent(productId) + "/sold", {
                method: "PATCH"
            });
            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }
            if (!res.ok) {
                var err = await res.json().catch(function () { return null; });
                await BmUi.showAlert("Gagal", (err && err.message) ? err.message : "Gagal menandai produk terjual.");
                markSoldBtn.disabled = false;
                return;
            }

            await BmUi.showAlert("Berhasil", "Produk telah ditandai sebagai SOLD.");
            await loadDetail();
        } catch (e) {
            await BmUi.showAlert("Error", "Tidak dapat terhubung ke server.");
            markSoldBtn.disabled = false;
        }
    });

    deleteProductBtn.addEventListener("click", async function () {
        var confirmed = await BmUi.showConfirm(
            "Delete Product",
            "Apakah Anda yakin ingin menghapus produk ini? Tindakan ini tidak dapat dibatalkan.",
            "Delete Product",
            true);
        if (!confirmed) {
            return;
        }

        deleteProductBtn.disabled = true;
        try {
            var res = await fetch("/api/proxy/products/" + encodeURIComponent(productId), {
                method: "DELETE"
            });
            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }
            if (!res.ok) {
                var err = await res.json().catch(function () { return null; });
                await BmUi.showAlert("Gagal", (err && err.message) ? err.message : "Gagal menghapus produk.");
                deleteProductBtn.disabled = false;
                return;
            }

            await BmUi.showAlert("Berhasil", "Produk berhasil dihapus.");
            window.location.href = "/";
        } catch (e) {
            await BmUi.showAlert("Error", "Tidak dapat terhubung ke server.");
            deleteProductBtn.disabled = false;
        }
    });

    loadDetail();
})();
