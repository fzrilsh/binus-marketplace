(function () {
    var myState = { page: 1, search: "" };
    var marketState = { page: 1, search: "" };

    var myGrid = document.getElementById("myListingsGrid");
    var myPagination = document.getElementById("myListingsPagination");
    var mySearchForm = document.getElementById("mySearchForm");
    var mySearchInput = document.getElementById("mySearchInput");

    var marketGrid = document.getElementById("marketplaceGrid");
    var marketPagination = document.getElementById("marketplacePagination");
    var marketSearchForm = document.getElementById("marketplaceSearchForm");
    var marketSearchInput = document.getElementById("marketplaceSearchInput");

    function buildCard(item, showSoldBadge) {
        var card = document.createElement("a");
        card.className = "product-card";
        card.href = "/ProductDetail/" + encodeURIComponent(item.idProduct);

        var thumbWrap = document.createElement("div");
        thumbWrap.className = "product-thumb-wrap";

        var img = document.createElement("img");
        img.className = "product-thumb";
        img.alt = item.name || "Product Image";
        img.src = BmFormat.mediaUrl(item.thumbnailUrl);
        BmFormat.attachImageFallback(img, "/images/placeholder.svg");
        thumbWrap.appendChild(img);

        if (showSoldBadge && item.isSold) {
            var badge = document.createElement("span");
            badge.className = "sold-badge";
            badge.textContent = "SOLD";
            thumbWrap.appendChild(badge);
        }

        card.appendChild(thumbWrap);

        var title = document.createElement("h3");
        title.className = "product-name";
        title.title = item.name || "";
        title.textContent = item.name || "";
        card.appendChild(title);

        var price = document.createElement("p");
        price.className = "product-price";
        price.textContent = BmFormat.idr(item.price);
        card.appendChild(price);

        return card;
    }

    function renderGrid(grid, data, emptyMessage, showSoldBadge) {
        grid.textContent = "";
        var items = data.items || [];
        if (items.length === 0) {
            var empty = document.createElement("div");
            empty.className = "grid-empty";
            empty.textContent = emptyMessage;
            grid.appendChild(empty);
            return;
        }
        items.forEach(function (item) {
            grid.appendChild(buildCard(item, showSoldBadge));
        });
    }

    function renderPagination(nav, data, onPageSelect) {
        nav.textContent = "";
        var totalPages = data.totalPages || 1;
        var current = data.page || 1;

        var prevBtn = document.createElement("button");
        prevBtn.type = "button";
        prevBtn.className = "page-btn";
        prevBtn.textContent = "« Prev";
        prevBtn.disabled = current <= 1;
        prevBtn.addEventListener("click", function () {
            if (current > 1) {
                onPageSelect(current - 1);
            }
        });
        nav.appendChild(prevBtn);

        for (var p = 1; p <= totalPages; p += 1) {
            (function (pageNum) {
                var btn = document.createElement("button");
                btn.type = "button";
                btn.className = "page-btn" + (pageNum === current ? " is-active" : "");
                btn.textContent = String(pageNum);
                btn.addEventListener("click", function () {
                    onPageSelect(pageNum);
                });
                nav.appendChild(btn);
            })(p);
        }

        var nextBtn = document.createElement("button");
        nextBtn.type = "button";
        nextBtn.className = "page-btn";
        nextBtn.textContent = "Next »";
        nextBtn.disabled = current >= totalPages;
        nextBtn.addEventListener("click", function () {
            if (current < totalPages) {
                onPageSelect(current + 1);
            }
        });
        nav.appendChild(nextBtn);
    }

    async function loadMyListings() {
        try {
            var url = "/api/proxy/products/my?search=" + encodeURIComponent(myState.search) + "&page=" + myState.page + "&pageSize=4";
            var res = await fetch(url);
            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }
            var data = await res.json();
            if (!res.ok) {
                throw new Error(data && data.message ? data.message : "Gagal memuat My Listings.");
            }
            renderGrid(myGrid, data, "Belum ada produk yang dijual.", true);
            renderPagination(myPagination, data, function (targetPage) {
                myState.page = targetPage;
                loadMyListings();
            });
        } catch (err) {
            BmUi.showToast(err.message || "Gagal memuat My Listings.", "error");
        }
    }

    async function loadMarketplace() {
        try {
            var url = "/api/proxy/products/marketplace?search=" + encodeURIComponent(marketState.search) + "&page=" + marketState.page + "&pageSize=4";
            var res = await fetch(url);
            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }
            var data = await res.json();
            if (!res.ok) {
                throw new Error(data && data.message ? data.message : "Gagal memuat Marketplace.");
            }
            renderGrid(marketGrid, data, "Tidak ada produk tersedia di Marketplace.", false);
            renderPagination(marketPagination, data, function (targetPage) {
                marketState.page = targetPage;
                loadMarketplace();
            });
        } catch (err) {
            BmUi.showToast(err.message || "Gagal memuat Marketplace.", "error");
        }
    }

    mySearchForm.addEventListener("submit", function (event) {
        event.preventDefault();
        myState.search = mySearchInput.value.trim();
        myState.page = 1;
        loadMyListings();
    });

    mySearchInput.addEventListener("keydown", function (event) {
        if (event.key === "Enter" && !event.isComposing) {
            event.preventDefault();
            myState.search = mySearchInput.value.trim();
            myState.page = 1;
            loadMyListings();
        }
    });

    marketplaceSearchForm.addEventListener("submit", function (event) {
        event.preventDefault();
        marketState.search = marketSearchInput.value.trim();
        marketState.page = 1;
        loadMarketplace();
    });

    marketSearchInput.addEventListener("keydown", function (event) {
        if (event.key === "Enter" && !event.isComposing) {
            event.preventDefault();
            marketState.search = marketSearchInput.value.trim();
            marketState.page = 1;
            loadMarketplace();
        }
    });

    loadMyListings();
    loadMarketplace();
})();
