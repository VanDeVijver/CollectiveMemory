// Dragging the photos of an album, or the clips, into order. Shared by both admin pages.

function showError(text) {
    var error = document.getElementById("pageError");
    error.textContent = text;
    error.hidden = !text;
    if (text) error.scrollIntoView({ block: "center" });
}

// The form carries the anti-forgery token.
function postForm(form, url, fields) {
    var data = new FormData(form);
    Object.keys(fields).forEach(function (name) { data.append(name, fields[name]); });
    // An expired login answers with a redirect to the login page.
    return fetch(url, { method: "POST", body: data }).then(function (r) { if (!r.ok || r.redirected) throw new Error(); });
}

// The form is posted with the new order; dragFrom selects what a mouse can drag, besides the grip.
function makeSortable(list, form, dragFrom) {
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
        saving = saving.then(function () { return postForm(form, form.action, { ids: ids }); })
            .then(function () { showError(""); })
            .catch(function () { showError("The new order could not be saved. Reload the page and try again."); });
    }

    // Puts an item in the place of another one, and lets the items in between slide to their new place.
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

    // Measured without the sliding, so an item on its way to a new place can't be hit by accident.
    function itemAt(x, y) {
        var box = list.getBoundingClientRect();
        x -= box.left;
        y -= box.top;
        return Array.from(list.children).find(function (li) {
            return x >= li.offsetLeft && x < li.offsetLeft + li.offsetWidth && y >= li.offsetTop && y < li.offsetTop + li.offsetHeight;
        });
    }

    list.addEventListener("pointerdown", function (e) {
        var grip = e.target.closest(".cm-photo-grip");
        // With a mouse the photo or clip itself can be dragged too; on a phone only the grip, so the page can still scroll.
        if (dragged || e.button !== 0 || !(grip || (e.pointerType === "mouse" && e.target.matches(dragFrom)))) return;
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
        var target = itemAt(e.clientX, e.clientY);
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
        if (!e.target.matches(".cm-photo-grip")) return;
        var next = e.key === "ArrowLeft" || e.key === "ArrowUp" ? li.previousElementSibling
            : e.key === "ArrowRight" || e.key === "ArrowDown" ? li.nextElementSibling : null;
        if (!next) return;
        e.preventDefault();
        moveTo(li, next);
        e.target.focus();
        save();
    });
}
