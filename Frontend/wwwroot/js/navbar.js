(function () {
    var bellBtn = document.getElementById("bellBtn");
    var bellBadge = document.getElementById("bellBadge");
    var notifDropdown = document.getElementById("notifDropdown");
    var notifList = document.getElementById("notifList");
    var avatarBtn = document.getElementById("avatarBtn");
    var avatarImg = document.getElementById("navAvatarImg");
    var profileDropdown = document.getElementById("profileDropdown");
    var logoutBtn = document.getElementById("logoutBtn");

    if (!bellBtn || !avatarBtn) {
        return;
    }

    BmFormat.attachImageFallback(avatarImg, "/images/default-avatar.svg");

    function closeAll() {
        notifDropdown.hidden = true;
        bellBtn.setAttribute("aria-expanded", "false");
        profileDropdown.hidden = true;
        avatarBtn.setAttribute("aria-expanded", "false");
    }

    async function loadNotifications() {
        try {
            var res = await fetch("/api/proxy/notifications");
            if (res.status === 401) {
                window.location.href = "/Login";
                return;
            }
            if (!res.ok) {
                return;
            }
            var data = await res.json();
            renderNotifications(data);
        } catch (err) {
        }
    }

    function renderNotifications(data) {
        var count = data.unreadCount || 0;
        if (count > 0) {
            bellBadge.textContent = String(count);
            bellBadge.hidden = false;
        } else {
            bellBadge.hidden = true;
        }

        notifList.textContent = "";
        var items = data.items || [];
        if (items.length === 0) {
            var empty = document.createElement("div");
            empty.className = "notif-empty";
            empty.textContent = "Belum ada notifikasi.";
            notifList.appendChild(empty);
            return;
        }

        items.forEach(function (item) {
            var row = document.createElement("button");
            row.type = "button";
            row.className = "notif-item" + (item.isRead ? "" : " is-unread");

            var thumb = document.createElement("img");
            thumb.className = "notif-thumb";
            thumb.alt = item.productName || "Product";
            thumb.src = BmFormat.mediaUrl(item.productThumbnailUrl);
            BmFormat.attachImageFallback(thumb, "/images/placeholder.svg");
            row.appendChild(thumb);

            var body = document.createElement("div");
            body.className = "notif-body";

            var top = document.createElement("div");
            top.className = "notif-top";

            var sender = document.createElement("span");
            sender.className = "notif-sender";
            sender.textContent = item.senderName;
            top.appendChild(sender);

            var time = document.createElement("span");
            time.className = "notif-time";
            time.textContent = BmFormat.relativeTime(item.createdAt);
            top.appendChild(time);

            body.appendChild(top);

            var preview = document.createElement("div");
            preview.className = "notif-preview";
            preview.textContent = item.messagePreview;
            body.appendChild(preview);

            row.appendChild(body);

            row.addEventListener("click", async function () {
                if (!item.isRead) {
                    await fetch("/api/proxy/notifications/" + encodeURIComponent(item.idNotification) + "/read", {
                        method: "PATCH"
                    }).catch(function () {});
                }
                window.location.href = "/ProductDetail/" + encodeURIComponent(item.idProduct);
            });

            notifList.appendChild(row);
        });
    }

    bellBtn.addEventListener("click", function (event) {
        event.stopPropagation();
        var willOpen = notifDropdown.hidden;
        closeAll();
        if (willOpen) {
            notifDropdown.hidden = false;
            bellBtn.setAttribute("aria-expanded", "true");
            loadNotifications();
        }
    });

    avatarBtn.addEventListener("click", function (event) {
        event.stopPropagation();
        var willOpen = profileDropdown.hidden;
        closeAll();
        if (willOpen) {
            profileDropdown.hidden = false;
            avatarBtn.setAttribute("aria-expanded", "true");
        }
    });

    if (logoutBtn) {
        logoutBtn.addEventListener("click", function () {
            try {
                window.localStorage.clear();
                window.sessionStorage.clear();
            } catch (e) {
            }
            window.location.href = "/Logout";
        });
    }

    document.addEventListener("click", function (event) {
        if (!notifDropdown.contains(event.target) && !bellBtn.contains(event.target) &&
            !profileDropdown.contains(event.target) && !avatarBtn.contains(event.target)) {
            closeAll();
        }
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            closeAll();
        }
    });

    window.BmNavbar = {
        reloadNotifications: loadNotifications,
        updateAvatar: function (url) {
            avatarImg.dataset.fallbackApplied = "";
            avatarImg.src = BmFormat.avatarUrl(url);
        }
    };

    loadNotifications();
})();
