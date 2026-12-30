(() => {
    "use strict";

    function initializeProfileCopy() {
        const profiles = document.querySelectorAll(".professional-profile");

        profiles.forEach((profile) => {
            const button = profile.querySelector("button[data-copy]");
            const status = profile.querySelector("#profile-copy-status");
            const fallback = profile.querySelector("[data-copy-fallback]");
            const fallbackInput = fallback
                ? fallback.querySelector("input")
                : null;

            if (!button || !status) {
                return;
            }

            let resetTimer;

            button.addEventListener("click", async () => {
                const value = button.getAttribute("data-copy");

                if (!value) {
                    status.textContent = "آدرس کارت در دسترس نیست.";
                    return;
                }

                window.clearTimeout(resetTimer);

                try {
                    if (
                        !window.isSecureContext ||
                        !navigator.clipboard ||
                        typeof navigator.clipboard.writeText !== "function"
                    ) {
                        throw new Error("Clipboard API unavailable");
                    }

                    await navigator.clipboard.writeText(value);

                    if (fallback) {
                        fallback.hidden = true;
                    }

                    status.textContent = "لینک کارت کپی شد.";

                    resetTimer = window.setTimeout(() => {
                        status.textContent = "";
                    }, 5000);
                } catch {
                    status.textContent =
                        "کپی خودکار ممکن نشد؛ آدرس را به‌صورت دستی کپی کنید.";

                    if (fallback && fallbackInput) {
                        fallback.hidden = false;
                        fallbackInput.focus();
                        fallbackInput.select();
                    }
                }
            });
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initializeProfileCopy, {
            once: true
        });
    } else {
        initializeProfileCopy();
    }
})();
