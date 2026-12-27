// Managing an album: uploading, captions, removing, and dragging the photos into order.
(function () {
    var error = document.getElementById("albumError");
    function showError(text) {
        error.textContent = text;
        error.hidden = !text;
        if (text) error.scrollIntoView({ block: "center" });
    }

    var list = document.getElementById("photoOrder");
    var orderForm = document.getElementById("orderForm");   // also carries the anti-forgery token

    function post(url, fields) {
        var data = new FormData(orderForm);
        Object.keys(fields).forEach(function (name) { data.append(name, fields[name]); });
        // An expired login answers with a redirect to the login page.
        return fetch(url, { method: "POST", body: data }).then(function (r) { if (!r.ok || r.redirected) throw new Error(); });
    }

    // ── Upload: starts as soon as photos are chosen or dropped on the box ──
    var upload = document.getElementById("uploadForm"), picker = upload.elements.photos;
    ["dragenter", "dragover"].forEach(function (n) { upload.addEventListener(n, function () { upload.classList.add("is-over"); }); });
    ["dragleave", "drop"].forEach(function (n) { upload.addEventListener(n, function () { upload.classList.remove("is-over"); }); });

    picker.addEventListener("change", function () {
        // The server checks the same limits, but it can only do so after the whole upload.
        var limits = upload.dataset, files = Array.from(picker.files), mb = 1024 * 1024;
        if (!files.length) return;
        var tooBig = files.filter(function (f) { return f.size > limits.maxFileBytes; });
        var total = files.reduce(function (sum, f) { return sum + f.size; }, 0);
        var text = files.length > limits.maxFiles ? "Choose at most " + limits.maxFiles + " photos at a time."
            : tooBig.length ? "Larger than " + limits.maxFileBytes / mb + " MB: " + tooBig.map(function (f) { return f.name; }).join(", ")
            : total > limits.maxTotalBytes ? "Together these photos are larger than " + limits.maxTotalBytes / mb + " MB. Upload them in smaller groups."
            : "";
        showError(text);
        if (text) { upload.reset(); return; }
        upload.classList.add("is-busy");
        upload.querySelector("span").textContent = files.length === 1 ? "Uploading 1 photo…" : "Uploading " + files.length + " photos…";
        upload.submit();
    });
    // Coming back with the browser's Back button must not show a stuck "Uploading".
    window.addEventListener("pageshow", function (e) { if (e.persisted) location.reload(); });

    // ── Caption and remove ──
    function editCaption(li, open) {
        var form = li.querySelector(".cm-photo-caption-form"), text = li.querySelector(".cm-photo-caption");
        form.hidden = !open;
        text.hidden = open;
        form.elements.caption.value = text.textContent;
        if (open) form.elements.caption.select();
        else li.querySelector(".cm-photo-pen").focus();
    }

    list.addEventListener("click", function (e) {
        var li = e.target.closest("li");
        if (e.target.closest(".cm-photo-pen")) editCaption(li, li.querySelector(".cm-photo-caption-form").hidden);
        var trash = e.target.closest(".cm-photo-trash");
        if (trash && confirm("Remove this photo?")) {
            post(trash.dataset.url, {}).then(function () { li.remove(); showError(""); })
                .catch(function () { showError("The photo could not be removed. Reload the page and try again."); });
        }
    });

    list.addEventListener("submit", function (e) {
        e.preventDefault();
        var li = e.target.closest("li"), value = e.target.elements.caption.value.trim();
        post(e.target.action, { caption: value }).then(function () {
            li.querySelector(".cm-photo-caption").textContent = value;
            li.querySelector(".cm-photo-thumb").alt = value || "Photo";
            editCaption(li, false);
            showError("");
        }).catch(function () { showError("The caption could not be saved. Reload the page and try again."); });
    });

    // ── Order ──
    // Pointer events instead of the browser's own drag and drop, which doesn't work on phones.
    var dragged = null, ghost, grabX, grabY, before = "";
    var calm = window.matchMedia("(prefers-reduced-motion: reduce)");

    function order() {
        return Array.from(list.children).map(function (li) { return li.dataset.id; }).join(",");
    }

    var saving = Promise.resolve();
    function save() {
        var ids = order();
        // One after the other, so the last order always wins.
        saving = saving.then(function () { return post(orderForm.action, { ids: ids }); })
            .then(function () { showError(""); })
            .catch(function () { showError("The new order could not be saved. Reload the page and try again."); });
    }

    // Puts a photo in the place of another one, and lets the photos in between slide to their new place.
    function moveTo(li, target) {
        var items = Array.from(list.children);
        var from = items.map(function (x) { return x.getBoundingClientRect(); });
        list.insertBefore(li, items.indexOf(target) > items.indexOf(li) ? target.nextSibling : target);
        if (calm.matches) return;
        items.forEach(function (x, i) {
            x.getAnimations().forEach(function (a) { a.cancel(); });
            var to = x.getBoundingClientRect(), dx = from[i].left - to.left, dy = from[i].top - to.top;
            if (dx || dy) x.animate([{ transform: "translate(" + dx + "px," + dy + "px)" }, { transform: "none" }], { duration: 180, easing: "ease-out" });
        });
    }

    // Measured without the sliding, so a photo on its way to a new place can't be hit by accident.
    function photoAt(x, y) {
        var box = list.getBoundingClientRect();
        x -= box.left;
        y -= box.top;
        return Array.from(list.children).find(function (li) {
            return x >= li.offsetLeft && x < li.offsetLeft + li.offsetWidth && y >= li.offsetTop && y < li.offsetTop + li.offsetHeight;
        });
    }

    list.addEventListener("pointerdown", function (e) {
        var grip = e.target.closest(".cm-photo-grip");
        // With a mouse the whole photo can be dragged; on a phone only the grip, so the page can still scroll.
        if (dragged || e.button !== 0 || !(grip || (e.pointerType === "mouse" && e.target.matches(".cm-photo-thumb")))) return;
        dragged = e.target.closest("li");
        before = order();
        var box = dragged.getBoundingClientRect();
        grabX = e.clientX - box.left;
        grabY = e.clientY - box.top;
        ghost = dragged.cloneNode(true);
        ghost.className = "cm-photo-ghost";
        ghost.setAttribute("aria-hidden", "true");
        ghost.style.cssText = "left:" + box.left + "px;top:" + box.top + "px;width:" + box.width + "px";
        document.body.append(ghost);
        dragged.classList.add("is-dragging");
        document.body.classList.add("is-sorting");
        list.setPointerCapture(e.pointerId);
    });

    list.addEventListener("pointermove", function (e) {
        if (!dragged) return;
        ghost.style.left = e.clientX - grabX + "px";
        ghost.style.top = e.clientY - grabY + "px";
        if (e.clientY < 80) window.scrollBy(0, -12);
        if (e.clientY > window.innerHeight - 80) window.scrollBy(0, 12);
        var target = photoAt(e.clientX, e.clientY);
        if (target && target !== dragged) moveTo(dragged, target);
    });

    function drop() {
        if (!dragged) return;
        ghost.remove();
        dragged.classList.remove("is-dragging");
        document.body.classList.remove("is-sorting");
        dragged = null;
        if (order() !== before) save();
    }
    list.addEventListener("pointerup", drop);
    list.addEventListener("pointercancel", drop);

    list.addEventListener("keydown", function (e) {
        var li = e.target.closest("li");
        if (e.key === "Escape" && e.target.name === "caption") editCaption(li, false);
        if (!e.target.matches(".cm-photo-grip")) return;
        var next = e.key === "ArrowLeft" || e.key === "ArrowUp" ? li.previousElementSibling
            : e.key === "ArrowRight" || e.key === "ArrowDown" ? li.nextElementSibling : null;
        if (!next) return;
        e.preventDefault();
        moveTo(li, next);
        e.target.focus();
        save();
    });
})();
