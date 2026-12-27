// Managing an album: uploading, captions and removing. Dragging the photos into order is in sortable.js.
(function () {
    var list = document.getElementById("photoOrder");
    var orderForm = document.getElementById("orderForm");

    function post(url, fields) { return postForm(orderForm, url, fields); }

    makeSortable(list, orderForm, ".cm-photo-thumb");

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

    list.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && e.target.name === "caption") editCaption(e.target.closest("li"), false);
    });
})();
