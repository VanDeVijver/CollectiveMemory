// Opens the photos of an album large on top of the page. Without JavaScript the links still open the large photo.
// The browser's own <dialog> handles Esc, keeps the focus inside, and returns it to the photo afterwards.
(function () {
    var dialog = document.getElementById("lightbox");
    var links = Array.from(document.querySelectorAll("#photoGrid a"));
    var image = dialog.querySelector("img");
    var caption = dialog.querySelector("figcaption");
    var current = 0;

    function show(index) {
        current = (index + links.length) % links.length;
        var link = links[current];
        image.removeAttribute("src");   // don't leave the previous photo up while the next one loads
        image.width = link.dataset.width;
        image.height = link.dataset.height;
        image.alt = link.querySelector("img").alt;
        image.src = link.href;
        caption.textContent = (link.dataset.caption ? link.dataset.caption + " · " : "") + (current + 1) + " / " + links.length;
        new Image().src = links[(current + 1) % links.length].href;   // have the next one ready
    }

    links.forEach(function (link, index) {
        link.addEventListener("click", function (e) {
            if (e.ctrlKey || e.metaKey || e.shiftKey) return;   // open in a new tab as usual
            e.preventDefault();
            show(index);
            dialog.showModal();
            document.documentElement.style.overflow = "hidden";
        });
    });

    var step = { ".cm-lightbox-prev": -1, ".cm-lightbox-next": 1 };
    Object.keys(step).forEach(function (selector) {
        var button = dialog.querySelector(selector);
        button.hidden = links.length < 2;
        button.addEventListener("click", function () { show(current + step[selector]); });
    });

    dialog.querySelector(".cm-lightbox-close").addEventListener("click", function () { dialog.close(); });
    dialog.addEventListener("close", function () { document.documentElement.style.overflow = ""; });
    dialog.addEventListener("keydown", function (e) {
        if (e.key === "ArrowLeft") show(current - 1);
        if (e.key === "ArrowRight") show(current + 1);
    });

    // Clicking the dark area next to the photo closes it.
    dialog.querySelector("figure").addEventListener("click", function (e) {
        if (e.target === e.currentTarget) dialog.close();
    });

    // Swipe sideways with one finger; two fingers zoom.
    var startX = null, startY;
    dialog.addEventListener("touchstart", function (e) {
        startX = e.touches.length === 1 ? e.touches[0].clientX : null;
        startY = e.touches[0].clientY;
    }, { passive: true });
    dialog.addEventListener("touchend", function (e) {
        if (startX === null) return;
        var dx = e.changedTouches[0].clientX - startX, dy = e.changedTouches[0].clientY - startY;
        startX = null;
        var zoomed = window.visualViewport && window.visualViewport.scale > 1.05;
        if (!zoomed && Math.abs(dx) > 50 && Math.abs(dx) > Math.abs(dy)) show(current + (dx < 0 ? 1 : -1));
    });
})();
