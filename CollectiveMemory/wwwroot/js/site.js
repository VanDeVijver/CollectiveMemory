// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Videos: starting one pauses all the others, which keep their position.
(function () {
    var youTubePlayers = [];

    function pauseOthers(playing) {
        document.querySelectorAll("video").forEach(function (v) { if (v !== playing) v.pause(); });
        youTubePlayers.forEach(function (p) { if (p !== playing && p.pauseVideo) p.pauseVideo(); });
    }

    // "play" doesn't bubble, so listen in the capture phase.
    document.addEventListener("play", function (e) { pauseOthers(e.target); }, true);

    // The hero video pauses once it is scrolled out of view (unless it plays in a picture-in-picture window).
    var hero = document.querySelector(".cm-hero-video");
    if (hero) {
        new IntersectionObserver(function (entries) {
            if (!entries[entries.length - 1].isIntersecting && document.pictureInPictureElement !== hero) hero.pause();
        }).observe(hero);
    }

    // YouTube's own script is only fetched when a visitor starts a YouTube clip.
    var api;
    function loadYouTube() {
        return api = api || new Promise(function (resolve) {
            window.onYouTubeIframeAPIReady = resolve;
            var script = document.createElement("script");
            script.src = "https://www.youtube.com/iframe_api";
            document.head.appendChild(script);
        });
    }

    document.querySelectorAll(".cm-clip-youtube").forEach(function (button) {
        button.addEventListener("click", function () {
            var frame = document.createElement("iframe");
            frame.className = "cm-clip-video";
            frame.title = button.getAttribute("aria-label").replace(/^Play /, "");
            frame.allow = "autoplay; accelerometer; encrypted-media; gyroscope; picture-in-picture; fullscreen";
            frame.referrerPolicy = "strict-origin-when-cross-origin";
            frame.allowFullscreen = true;
            frame.src = button.dataset.embed + "?autoplay=1&playsinline=1&enablejsapi=1&origin=" + encodeURIComponent(location.origin);
            button.replaceWith(frame);
            frame.focus();
            pauseOthers(null);
            loadYouTube().then(function () {
                var player = new YT.Player(frame, {
                    events: {
                        onStateChange: function (e) { if (e.data === YT.PlayerState.PLAYING) pauseOthers(player); }
                    }
                });
                youTubePlayers.push(player);
            });
        });
    });

    // Clips carousel: pause when a page is left, and load a page's videos when it is shown.
    var carousel = document.getElementById("clipCarousel");
    if (!carousel) return;

    carousel.addEventListener("slide.bs.carousel", function (e) {
        pauseOthers(null);
        e.relatedTarget.querySelectorAll('video[preload="none"]').forEach(function (v) {
            v.preload = "metadata";
            v.load();
        });
    });
})();
