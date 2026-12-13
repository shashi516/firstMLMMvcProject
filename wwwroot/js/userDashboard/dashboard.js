(function () {
    var linkEl = document.getElementById('dxInviteLink');
    if (!linkEl) return;

    var link = linkEl.href;
    var toast = document.getElementById('dxToast');
    var timer;

    function showToast(msg) {
        toast.textContent = msg;
        toast.classList.add('show');
        clearTimeout(timer);
        timer = setTimeout(function () { toast.classList.remove('show'); }, 2000);
    }

    function fallbackCopy(text) {
        var ta = document.createElement('textarea');
        ta.value = text;
        ta.style.position = 'fixed';
        ta.style.opacity = '0';
        document.body.appendChild(ta);
        ta.select();
        try { document.execCommand('copy'); } catch (e) { }
        document.body.removeChild(ta);
    }

    document.getElementById('dxCopyBtn').addEventListener('click', function () {
        if (navigator.clipboard && window.isSecureContext) {
            navigator.clipboard.writeText(link).catch(function () { fallbackCopy(link); });
        } else {
            fallbackCopy(link);
        }
        showToast('Link copied');
    });

    document.getElementById('dxWaBtn').addEventListener('click', function () {
        var msg = 'Hey! This is your invitation link:\n' + link;
        window.open('https://api.whatsapp.com/send?text=' + encodeURIComponent(msg), '_blank', 'noopener');
    });

    document.getElementById('dxTgBtn').addEventListener('click', function () {
        var msg = 'Hey! Check out this link:\n' + link;
        window.open('https://t.me/share/url?url=' + encodeURIComponent(link) + '&text=' + encodeURIComponent(msg), '_blank', 'noopener');
    });
})();
