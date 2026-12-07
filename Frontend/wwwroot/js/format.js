window.BmFormat = {
    idr: function (value) {
        var number = Math.round(Number(value) || 0);
        var negative = number < 0;
        var text = String(Math.abs(number));
        var grouped = "";
        while (text.length > 3) {
            grouped = "." + text.slice(-3) + grouped;
            text = text.slice(0, -3);
        }
        return (negative ? "-IDR " : "IDR ") + text + grouped;
    },
    mediaUrl: function (rawUrl) {
        if (!rawUrl) {
            return "/images/placeholder.svg";
        }
        if (rawUrl.indexOf("http://") === 0 || rawUrl.indexOf("https://") === 0 || rawUrl.indexOf("data:") === 0) {
            return rawUrl;
        }
        if (rawUrl.indexOf("/uploads/") === 0) {
            return "/media/" + rawUrl.slice("/uploads/".length);
        }
        if (rawUrl.indexOf("/") === 0) {
            return rawUrl;
        }
        return "/media/" + rawUrl;
    },
    avatarUrl: function (rawUrl) {
        if (!rawUrl) {
            return "/images/default-avatar.svg";
        }
        if (rawUrl.indexOf("/uploads/") === 0) {
            return "/media/" + rawUrl.slice("/uploads/".length);
        }
        return rawUrl;
    },
    relativeTime: function (isoDate) {
        if (!isoDate) {
            return "just now";
        }
        var date = new Date(isoDate);
        if (isNaN(date.getTime())) {
            return "just now";
        }
        var seconds = Math.max(0, Math.floor((Date.now() - date.getTime()) / 1000));
        if (seconds < 60) {
            return "just now";
        }
        var minutes = Math.floor(seconds / 60);
        if (minutes < 60) {
            return minutes === 1 ? "1 min ago" : minutes + " mins ago";
        }
        var hours = Math.floor(minutes / 60);
        if (hours < 24) {
            return hours + " hour ago";
        }
        var days = Math.floor(hours / 24);
        return days + " day ago";
    },
    isAllowedImageFile: function (file) {
        if (!file || !file.name) {
            return false;
        }
        var lower = file.name.toLowerCase();
        return lower.endsWith(".jpg") || lower.endsWith(".jpeg") || lower.endsWith(".png");
    },
    attachImageFallback: function (img, fallbackSrc) {
        if (!img) {
            return;
        }
        img.addEventListener("error", function () {
            if (img.dataset.fallbackApplied === "1") {
                return;
            }
            img.dataset.fallbackApplied = "1";
            img.src = fallbackSrc || "/images/placeholder.svg";
        });
    }
};

window.BmUi = (function () {
    function showToast(message, type) {
        var stack = document.getElementById("toastStack");
        if (!stack) {
            return;
        }
        var toast = document.createElement("div");
        toast.className = "toast " + (type === "error" ? "error" : "success");

        var text = document.createElement("span");
        text.textContent = message;
        toast.appendChild(text);

        var closeBtn = document.createElement("button");
        closeBtn.type = "button";
        closeBtn.className = "toast-close";
        closeBtn.setAttribute("aria-label", "Close notification");
        closeBtn.textContent = "×";
        closeBtn.addEventListener("click", function () {
            toast.remove();
        });
        toast.appendChild(closeBtn);

        stack.appendChild(toast);
        window.setTimeout(function () {
            if (toast.parentNode) {
                toast.remove();
            }
        }, 4200);
    }

    function showAlert(title, message) {
        return new Promise(function (resolve) {
            var dialog = document.getElementById("alertDialog");
            if (!dialog || typeof dialog.showModal !== "function") {
                showToast(message, "success");
                resolve();
                return;
            }
            document.getElementById("alertDialogTitle").textContent = title || "Informasi";
            document.getElementById("alertDialogMessage").textContent = message || "";
            function onClose() {
                dialog.removeEventListener("close", onClose);
                dialog.returnValue = "";
                resolve();
            }
            dialog.addEventListener("close", onClose);
            dialog.showModal();
        });
    }

    function showConfirm(title, message, confirmLabel, isDanger) {
        return new Promise(function (resolve) {
            var dialog = document.getElementById("confirmDialog");
            if (!dialog || typeof dialog.showModal !== "function") {
                resolve(false);
                return;
            }
            document.getElementById("confirmDialogTitle").textContent = title || "Konfirmasi";
            document.getElementById("confirmDialogMessage").textContent = message || "";
            var okBtn = document.getElementById("confirmDialogOk");
            okBtn.textContent = confirmLabel || "Confirm";
            okBtn.className = "btn " + (isDanger ? "btn-danger" : "btn-success");

            function onClose() {
                dialog.removeEventListener("close", onClose);
                var confirmed = dialog.returnValue === "confirm";
                dialog.returnValue = "";
                resolve(confirmed);
            }
            dialog.addEventListener("close", onClose);
            dialog.showModal();
        });
    }

    function setFieldError(inputOrWrap, message) {
        var field = inputOrWrap.classList.contains("field") || inputOrWrap.classList.contains("comment-input-wrap")
            ? inputOrWrap
            : inputOrWrap.closest(".field");
        if (!field) {
            return;
        }
        var err = field.querySelector(".field-error");
        if (message) {
            field.classList.add("has-error");
            if (err) {
                err.textContent = message;
            }
            var control = field.querySelector("input, select, textarea");
            if (control) {
                control.setAttribute("aria-invalid", "true");
            }
        } else {
            field.classList.remove("has-error");
            if (err) {
                err.textContent = "";
            }
            var ctrl = field.querySelector("input, select, textarea");
            if (ctrl) {
                ctrl.removeAttribute("aria-invalid");
            }
        }
    }

    return {
        showToast: showToast,
        showAlert: showAlert,
        showConfirm: showConfirm,
        setFieldError: setFieldError
    };
})();
